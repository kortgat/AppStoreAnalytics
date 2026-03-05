using AppStoreAnalytics.Application.DTOs;
using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Application.Interfaces;

public interface IStoreApiClient
{
    StoreType StoreType { get; }
    Task<IReadOnlyList<DailyInstallPointDto>> FetchDailyInstallsAsync(string bundleId, DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<RatingSummaryDto?> FetchRatingsAsync(string bundleId, CancellationToken ct = default);
    Task<IReadOnlyList<ReviewDto>> FetchReviewsAsync(string bundleId, string? pageToken, CancellationToken ct = default);
    Task<IReadOnlyList<CountryBreakdownDto>> FetchCountryBreakdownAsync(string bundleId, DateOnly from, DateOnly to, CancellationToken ct = default);
}
