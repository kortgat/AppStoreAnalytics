using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Domain.Entities;

public class Rating
{
    public long Id { get; set; }
    public int AppId { get; set; }
    public StoreType StoreType { get; set; }
    public DateOnly Date { get; set; }
    public int OneStar { get; set; }
    public int TwoStar { get; set; }
    public int ThreeStar { get; set; }
    public int FourStar { get; set; }
    public int FiveStar { get; set; }
    public double AverageRating { get; set; }
    public long TotalRatings { get; set; }

    public App App { get; set; } = null!;
}
