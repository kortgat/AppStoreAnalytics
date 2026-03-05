using AppStoreAnalytics.Application.DTOs;
using AppStoreAnalytics.Application.Interfaces;
using AppStoreAnalytics.Domain.Entities;
using AppStoreAnalytics.Domain.Enums;
using AppStoreAnalytics.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace AppStoreAnalytics.Application.Services;

public class IngestionOrchestrator(
    IEnumerable<IIngestionService> ingestionServices,
    IRepository<App> appRepository,
    IRepository<IngestionLog> logRepository,
    IUnitOfWork unitOfWork,
    ILogger<IngestionOrchestrator> logger)
{
    public async Task RunAllAsync(CancellationToken ct = default)
    {
        var apps = await appRepository.GetAllAsync(ct);

        foreach (var app in apps)
        {
            foreach (var service in ingestionServices)
            {
                try
                {
                    logger.LogInformation("Starting {Store} ingestion for app {AppName} (ID: {AppId})",
                        service.StoreType, app.Name, app.Id);

                    var log = new IngestionLog
                    {
                        AppId = app.Id,
                        StoreType = service.StoreType,
                        Status = IngestionStatus.Running,
                        StartedAt = DateTime.UtcNow
                    };
                    await logRepository.AddAsync(log, ct);
                    await unitOfWork.SaveChangesAsync(ct);

                    var result = await service.IngestAsync(app.Id, ct);

                    log.Status = result.Success ? IngestionStatus.Completed : IngestionStatus.Failed;
                    log.CompletedAt = DateTime.UtcNow;
                    log.RecordsProcessed = result.RecordsProcessed;
                    log.ErrorMessage = result.ErrorMessage;
                    logRepository.Update(log);
                    await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation("Completed {Store} ingestion for app {AppName}: {Records} records",
                        service.StoreType, app.Name, result.RecordsProcessed);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed {Store} ingestion for app {AppName}",
                        service.StoreType, app.Name);
                }
            }
        }
    }

    public async Task RunForStoreAsync(StoreType storeType, int appId, CancellationToken ct = default)
    {
        var service = ingestionServices.FirstOrDefault(s => s.StoreType == storeType)
            ?? throw new InvalidOperationException($"No ingestion service registered for {storeType}");

        await service.IngestAsync(appId, ct);
    }
}
