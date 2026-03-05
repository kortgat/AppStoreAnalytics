using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Domain.Entities;

public class DailyInstall
{
    public long Id { get; set; }
    public int AppId { get; set; }
    public StoreType StoreType { get; set; }
    public DateOnly Date { get; set; }
    public long InstallCount { get; set; }
    public long ActiveDevices { get; set; }
    public string? CountryCode { get; set; }

    public App App { get; set; } = null!;
}
