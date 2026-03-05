namespace AppStoreAnalytics.Application.DTOs;

public class DashboardViewModel
{
    public long TotalInstalls { get; set; }
    public IReadOnlyList<InstallSummaryDto> InstallsByStore { get; set; } = [];
    public IReadOnlyList<DailyInstallPointDto> CombinedDailyInstalls { get; set; } = [];
    public IReadOnlyList<RatingSummaryDto> RatingsByStore { get; set; } = [];
    public IReadOnlyList<ReviewDto> RecentReviews { get; set; } = [];
    public IReadOnlyList<CountryBreakdownDto> CountryBreakdowns { get; set; } = [];
}
