using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Domain.Entities;

public class StoreCredential
{
    public int Id { get; set; }
    public int AppId { get; set; }
    public StoreType StoreType { get; set; }
    public required string EncryptedCredentials { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public App App { get; set; } = null!;
}
