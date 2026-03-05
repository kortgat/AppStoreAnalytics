using AppStoreAnalytics.Application.DTOs;
using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Application.Interfaces;

public interface IIngestionService
{
    StoreType StoreType { get; }
    Task<IngestionResultDto> IngestAsync(int appId, CancellationToken ct = default);
}
