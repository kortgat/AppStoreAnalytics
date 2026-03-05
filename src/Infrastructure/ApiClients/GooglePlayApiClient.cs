using AppStoreAnalytics.Application.DTOs;
using AppStoreAnalytics.Application.Interfaces;
using AppStoreAnalytics.Domain.Enums;
using AppStoreAnalytics.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AppStoreAnalytics.Infrastructure.ApiClients;

public class GooglePlayApiClient(
    HttpClient httpClient,
    IOptions<AppStoreCredentials> credentials,
    ILogger<GooglePlayApiClient> logger) : IStoreApiClient
{
    private readonly GooglePlayCredentials _creds = credentials.Value.GooglePlay;

    public StoreType StoreType => StoreType.GooglePlay;

    public async Task<IReadOnlyList<DailyInstallPointDto>> FetchDailyInstallsAsync(
        string bundleId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        logger.LogInformation("Fetching Google Play daily installs for {BundleId} from {From} to {To}",
            bundleId, from, to);

        // TODO: Implement actual Google Play Developer Reporting API call
        // POST https://playdeveloperreporting.googleapis.com/v1beta1/apps/{bundleId}/...
        // Authorization: Bearer {access_token from service account}
        await Task.CompletedTask;

        return [];
    }

    public async Task<RatingSummaryDto?> FetchRatingsAsync(string bundleId, CancellationToken ct = default)
    {
        logger.LogInformation("Fetching Google Play ratings for {BundleId}", bundleId);

        // TODO: Implement actual Google Play Developer API v3 call
        // GET https://androidpublisher.googleapis.com/androidpublisher/v3/applications/{bundleId}/reviews
        await Task.CompletedTask;

        return null;
    }

    public async Task<IReadOnlyList<ReviewDto>> FetchReviewsAsync(
        string bundleId, string? pageToken, CancellationToken ct = default)
    {
        logger.LogInformation("Fetching Google Play reviews for {BundleId}, page {Page}", bundleId, pageToken ?? "1");

        // TODO: Implement actual Google Play Developer API v3 reviews endpoint
        // GET https://androidpublisher.googleapis.com/androidpublisher/v3/applications/{bundleId}/reviews?token={pageToken}
        await Task.CompletedTask;

        return [];
    }

    public async Task<IReadOnlyList<CountryBreakdownDto>> FetchCountryBreakdownAsync(
        string bundleId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        logger.LogInformation("Fetching Google Play country breakdown for {BundleId}", bundleId);

        // TODO: Implement actual Google Play Developer Reporting API with country dimension
        await Task.CompletedTask;

        return [];
    }
}
