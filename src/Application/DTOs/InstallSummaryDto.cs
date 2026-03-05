using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Application.DTOs;

public record InstallSummaryDto(
    StoreType StoreType,
    long TotalInstalls,
    long ActiveDevices,
    IReadOnlyList<DailyInstallPointDto> DailyData);

public record DailyInstallPointDto(DateOnly Date, long Installs);
