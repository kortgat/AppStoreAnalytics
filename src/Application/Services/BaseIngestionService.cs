using AppStoreAnalytics.Application.DTOs;
using AppStoreAnalytics.Application.Interfaces;
using AppStoreAnalytics.Domain.Entities;
using AppStoreAnalytics.Domain.Enums;
using AppStoreAnalytics.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace AppStoreAnalytics.Application.Services;

public abstract class BaseIngestionService(
    IStoreApiClient apiClient,
    IRepository<App> appRepository,
    IRepository<DailyInstall> installRepository,
    IRepository<Rating> ratingRepository,
    IRepository<Review> reviewRepository,
    IUnitOfWork unitOfWork,
    ILogger logger) : IIngestionService
{
    public StoreType StoreType => apiClient.StoreType;

    public async Task<IngestionResultDto> IngestAsync(int appId, CancellationToken ct = default)
    {
        var recordCount = 0;

        try
        {
            var app = await appRepository.GetByIdAsync(appId, ct)
                ?? throw new InvalidOperationException($"App with ID {appId} not found");

            var to = DateOnly.FromDateTime(DateTime.UtcNow);
            var from = to.AddDays(-1);

            // Fetch daily installs
            var installs = await apiClient.FetchDailyInstallsAsync(app.BundleId, from, to, ct);
            foreach (var point in installs)
            {
                await installRepository.AddAsync(new DailyInstall
                {
                    AppId = appId,
                    StoreType = StoreType,
                    Date = point.Date,
                    InstallCount = point.Installs
                }, ct);
                recordCount++;
            }

            // Fetch country breakdowns
            var countries = await apiClient.FetchCountryBreakdownAsync(app.BundleId, from, to, ct);
            foreach (var cb in countries)
            {
                await installRepository.AddAsync(new DailyInstall
                {
                    AppId = appId,
                    StoreType = StoreType,
                    Date = to,
                    InstallCount = cb.Installs,
                    CountryCode = cb.CountryCode
                }, ct);
                recordCount++;
            }

            // Fetch ratings
            var rating = await apiClient.FetchRatingsAsync(app.BundleId, ct);
            if (rating is not null)
            {
                await ratingRepository.AddAsync(new Rating
                {
                    AppId = appId,
                    StoreType = StoreType,
                    Date = to,
                    OneStar = rating.OneStar,
                    TwoStar = rating.TwoStar,
                    ThreeStar = rating.ThreeStar,
                    FourStar = rating.FourStar,
                    FiveStar = rating.FiveStar,
                    AverageRating = rating.AverageRating,
                    TotalRatings = rating.TotalRatings
                }, ct);
                recordCount++;
            }

            // Fetch reviews (paginated)
            string? pageToken = null;
            do
            {
                var reviews = await apiClient.FetchReviewsAsync(app.BundleId, pageToken, ct);
                if (reviews.Count == 0) break;

                foreach (var r in reviews)
                {
                    var existing = await reviewRepository.FindAsync(
                        rv => rv.AppId == appId &&
                              rv.StoreType == StoreType &&
                              rv.ExternalReviewId == r.Id.ToString(), ct);

                    if (existing.Count == 0)
                    {
                        await reviewRepository.AddAsync(new Review
                        {
                            AppId = appId,
                            StoreType = StoreType,
                            ExternalReviewId = r.Id.ToString(),
                            AuthorName = r.AuthorName,
                            StarRating = r.StarRating,
                            Title = r.Title,
                            Body = r.Body,
                            CountryCode = r.CountryCode,
                            ReviewDate = r.ReviewDate
                        }, ct);
                        recordCount++;
                    }
                }

                pageToken = null; // Single page for now; extend with actual pagination tokens
            } while (pageToken is not null);

            await unitOfWork.SaveChangesAsync(ct);

            return new IngestionResultDto(StoreType, recordCount, true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ingestion failed for {Store}, app {AppId}", StoreType, appId);
            return new IngestionResultDto(StoreType, recordCount, false, ex.Message);
        }
    }
}
