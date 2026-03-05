using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Domain.Entities;

public class App
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string BundleId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<DailyInstall> DailyInstalls { get; set; } = [];
    public ICollection<Rating> Ratings { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
    public ICollection<StoreCredential> StoreCredentials { get; set; } = [];
}
