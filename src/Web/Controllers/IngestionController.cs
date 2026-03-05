using AppStoreAnalytics.Application.Services;
using AppStoreAnalytics.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace AppStoreAnalytics.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class IngestionController(
    IngestionOrchestrator orchestrator,
    ILogger<IngestionController> logger) : ControllerBase
{
    [HttpPost("run-all")]
    public async Task<IActionResult> RunAll(CancellationToken ct)
    {
        logger.LogInformation("Manual ingestion triggered for all stores");
        await orchestrator.RunAllAsync(ct);
        return Ok(new { message = "Ingestion completed for all stores" });
    }

    [HttpPost("run/{storeType}/{appId:int}")]
    public async Task<IActionResult> RunForStore(StoreType storeType, int appId, CancellationToken ct)
    {
        logger.LogInformation("Manual ingestion triggered for {Store}, app {AppId}", storeType, appId);
        await orchestrator.RunForStoreAsync(storeType, appId, ct);
        return Ok(new { message = $"Ingestion completed for {storeType}" });
    }
}
