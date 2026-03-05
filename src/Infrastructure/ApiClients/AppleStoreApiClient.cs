using AppStoreAnalytics.Application.DTOs;
using AppStoreAnalytics.Application.Interfaces;
using AppStoreAnalytics.Domain.Enums;
using AppStoreAnalytics.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AppStoreAnalytics.Infrastructure.ApiClients;

public class AppleStoreApiClient(
    HttpClient httpClient,
    IOptions<AppStoreCredentials> credentials,
    ILogger<AppleStoreApiClient> logger) : IStoreApiClient
{
    private readonly AppleCredentials _creds = credentials.Value.Apple;

    public StoreType StoreType => StoreType.Apple;

    public async Task<IReadOnlyList<DailyInstallPointDto>> FetchDailyInstallsAsync(
        string bundleId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        logger.LogInformation("Fetching Apple App Store daily installs for {BundleId} from {From} to {To}",
            bundleId, from, to);

        // TODO: Implement App Store Connect API
        // Generate JWT from IssuerId, KeyId, PrivateKeyPath
        // GET https://api.appstoreconnect.apple.com/v1/salesReports
        // or GET https://api.appstoreconnect.apple.com/v1/analyticsReportRequests
        await Task.CompletedTask;

        return [];
    }

    public async Task<RatingSummaryDto?> FetchRatingsAsync(string bundleId, CancellationToken ct = default)
    {
        logger.LogInformation("Fetching Apple App Store ratings for {BundleId}", bundleId);

        // TODO: Implement App Store Connect API for ratings
        // GET https://api.appstoreconnect.apple.com/v1/apps/{appId}/customerReviews
        await Task.CompletedTask;

        return null;
    }

    public async Task<IReadOnlyList<ReviewDto>> FetchReviewsAsync(
        string bundleId, string? pageToken, CancellationToken ct = default)
    {
        logger.LogInformation("Fetching Apple App Store reviews for {BundleId}, page {Page}", bundleId, pageToken ?? "1");

        // TODO: Implement App Store Connect API for reviews
        // GET https://api.appstoreconnect.apple.com/v1/apps/{appId}/customerReviews
        await Task.CompletedTask;

        return [];
    }

    public async Task<IReadOnlyList<CountryBreakdownDto>> FetchCountryBreakdownAsync(
        string bundleId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        logger.LogInformation("Fetching Apple App Store country breakdown for {BundleId}", bundleId);

        // TODO: Implement App Store Connect Analytics API with territory filter
        await Task.CompletedTask;

        return [];
    }
}
