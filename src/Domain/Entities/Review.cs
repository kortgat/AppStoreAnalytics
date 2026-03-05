using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Domain.Entities;

public class Review
{
    public long Id { get; set; }
    public int AppId { get; set; }
    public StoreType StoreType { get; set; }
    public required string ExternalReviewId { get; set; }
    public required string AuthorName { get; set; }
    public int StarRating { get; set; }
    public string? Title { get; set; }
    public required string Body { get; set; }
    public string? CountryCode { get; set; }
    public string? Language { get; set; }
    public DateTime ReviewDate { get; set; }
    public DateTime FetchedAt { get; set; } = DateTime.UtcNow;

    public App App { get; set; } = null!;
}
