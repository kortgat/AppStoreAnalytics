using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Application.DTOs;

public record IngestionResultDto(
    StoreType StoreType,
    int RecordsProcessed,
    bool Success,
    string? ErrorMessage = null);
