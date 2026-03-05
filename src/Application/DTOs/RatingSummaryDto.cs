using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Application.DTOs;

public record RatingSummaryDto(
    StoreType StoreType,
    double AverageRating,
    long TotalRatings,
    int OneStar,
    int TwoStar,
    int ThreeStar,
    int FourStar,
    int FiveStar);
