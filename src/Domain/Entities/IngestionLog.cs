using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Domain.Entities;

public class IngestionLog
{
    public long Id { get; set; }
    public int AppId { get; set; }
    public StoreType StoreType { get; set; }
    public IngestionStatus Status { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int RecordsProcessed { get; set; }
    public string? ErrorMessage { get; set; }

    public App App { get; set; } = null!;
}
