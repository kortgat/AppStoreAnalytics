using AppStoreAnalytics.Application.Services;
using Microsoft.Extensions.Logging;
using Quartz;

namespace AppStoreAnalytics.Infrastructure.Jobs;

[DisallowConcurrentExecution]
public class DailyIngestionJob(
    IngestionOrchestrator orchestrator,
    ILogger<DailyIngestionJob> logger) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("Daily ingestion job started at {Time}", DateTime.UtcNow);

        try
        {
            await orchestrator.RunAllAsync(context.CancellationToken);
            logger.LogInformation("Daily ingestion job completed at {Time}", DateTime.UtcNow);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Daily ingestion job failed");
            throw new JobExecutionException(ex, refireImmediately: false);
        }
    }
}
