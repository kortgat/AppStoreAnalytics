using AppStoreAnalytics.Application.DTOs;
using AppStoreAnalytics.Application.Interfaces;
using AppStoreAnalytics.Domain.Entities;
using AppStoreAnalytics.Domain.Enums;
using AppStoreAnalytics.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace AppStoreAnalytics.Application.Services;

public class DashboardService(
    IRepository<DailyInstall> installRepository,
    IRepository<Rating> ratingRepository,
    IRepository<Review> reviewRepository,
    ILogger<DashboardService> logger) : IDashboardService
{
    public async Task<DashboardViewModel> GetDashboardAsync(int appId, int days = 30, CancellationToken ct = default)
    {
        var fromDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-days));

        // Get installs per store
        var allInstalls = await installRepository.FindAsync(
            i => i.AppId == appId && i.Date >= fromDate && i.CountryCode == null, ct);

        var installsByStore = allInstalls
            .GroupBy(i => i.StoreType)
            .Select(g => new InstallSummaryDto(
                g.Key,
                g.Sum(x => x.InstallCount),
                g.Sum(x => x.ActiveDevices),
                g.OrderBy(x => x.Date)
                 .Select(x => new DailyInstallPointDto(x.Date, x.InstallCount))
                 .ToList()))
            .ToList();

        // Combined daily installs
        var combinedDaily = allInstalls
            .GroupBy(i => i.Date)
            .OrderBy(g => g.Key)
            .Select(g => new DailyInstallPointDto(g.Key, g.Sum(x => x.InstallCount)))
            .ToList();

        // Ratings per store (latest)
        var allRatings = await ratingRepository.FindAsync(r => r.AppId == appId, ct);
        var ratingsByStore = allRatings
            .GroupBy(r => r.StoreType)
            .Select(g =>
            {
                var latest = g.OrderByDescending(r => r.Date).First();
                return new RatingSummaryDto(
                    g.Key, latest.AverageRating, latest.TotalRatings,
                    latest.OneStar, latest.TwoStar, latest.ThreeStar,
                    latest.FourStar, latest.FiveStar);
            })
            .ToList();

        // Recent reviews
        var reviews = await GetReviewsAsync(appId, 1, 20, ct);

        // Country breakdowns
        var countryInstalls = await installRepository.FindAsync(
            i => i.AppId == appId && i.Date >= fromDate && i.CountryCode != null, ct);

        var countryBreakdowns = countryInstalls
            .GroupBy(i => new { i.CountryCode, i.StoreType })
            .Select(g => new CountryBreakdownDto(
                g.Key.CountryCode!,
                g.Key.CountryCode!,
                g.Sum(x => x.InstallCount),
                g.Key.StoreType))
            .OrderByDescending(c => c.Installs)
            .ToList();

        return new DashboardViewModel
        {
            TotalInstalls = installsByStore.Sum(s => s.TotalInstalls),
            InstallsByStore = installsByStore,
            CombinedDailyInstalls = combinedDaily,
            RatingsByStore = ratingsByStore,
            RecentReviews = reviews,
            CountryBreakdowns = countryBreakdowns
        };
    }

    public async Task<IReadOnlyList<ReviewDto>> GetReviewsAsync(int appId, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var allReviews = await reviewRepository.FindAsync(r => r.AppId == appId, ct);

        return allReviews
            .OrderByDescending(r => r.ReviewDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new ReviewDto(
                r.Id, r.StoreType, r.AuthorName, r.StarRating,
                r.Title, r.Body, r.CountryCode, r.ReviewDate))
            .ToList();
    }
}
