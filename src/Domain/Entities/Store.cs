using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Domain.Entities;

public class Store
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public StoreType StoreType { get; set; }
}
