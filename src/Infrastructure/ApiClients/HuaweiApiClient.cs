using AppStoreAnalytics.Application.DTOs;
using AppStoreAnalytics.Application.Interfaces;
using AppStoreAnalytics.Domain.Enums;
using AppStoreAnalytics.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AppStoreAnalytics.Infrastructure.ApiClients;

public class HuaweiApiClient(
    HttpClient httpClient,
    IOptions<AppStoreCredentials> credentials,
    ILogger<HuaweiApiClient> logger) : IStoreApiClient
{
    private readonly HuaweiCredentials _creds = credentials.Value.Huawei;

    public StoreType StoreType => StoreType.Huawei;

    public async Task<IReadOnlyList<DailyInstallPointDto>> FetchDailyInstallsAsync(
        string bundleId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        logger.LogInformation("Fetching Huawei AppGallery daily installs for {BundleId} from {From} to {To}",
            bundleId, from, to);

        // TODO: Implement Huawei AppGallery Connect API
        // 1. POST https://connect-api.cloud.huawei.com/api/oauth2/v1/token (get access token)
        // 2. GET https://connect-api.cloud.huawei.com/api/report/distribution-operation-quality/v1/...
        await Task.CompletedTask;

        return [];
    }

    public async Task<RatingSummaryDto?> FetchRatingsAsync(string bundleId, CancellationToken ct = default)
    {
        logger.LogInformation("Fetching Huawei AppGallery ratings for {BundleId}", bundleId);

        // TODO: Implement Huawei AppGallery Connect API for ratings
        await Task.CompletedTask;

        return null;
    }

    public async Task<IReadOnlyList<ReviewDto>> FetchReviewsAsync(
        string bundleId, string? pageToken, CancellationToken ct = default)
    {
        logger.LogInformation("Fetching Huawei AppGallery reviews for {BundleId}, page {Page}", bundleId, pageToken ?? "1");

        // TODO: Implement Huawei AppGallery Connect API for comments
        // GET https://connect-api.cloud.huawei.com/api/comment/v1/...
        await Task.CompletedTask;

        return [];
    }

    public async Task<IReadOnlyList<CountryBreakdownDto>> FetchCountryBreakdownAsync(
        string bundleId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        logger.LogInformation("Fetching Huawei AppGallery country breakdown for {BundleId}", bundleId);

        // TODO: Implement Huawei AppGallery Connect API with country dimension
        await Task.CompletedTask;

        return [];
    }
}
