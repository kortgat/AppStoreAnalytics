namespace AppStoreAnalytics.IntegrationTests;

/// <summary>
/// Placeholder for integration tests.
/// These tests require a running PostgreSQL instance.
/// Use Docker Compose to start the database before running.
/// </summary>
public class IngestionEndpointTests
{
    [Fact(Skip = "Requires running PostgreSQL instance")]
    public async Task RunAll_WithValidApiKey_ReturnsOk()
    {
        // TODO: Use WebApplicationFactory<Program> to spin up test server
        // Set X-Api-Key header and POST to /api/ingestion/run-all
        await Task.CompletedTask;
    }

    [Fact(Skip = "Requires running PostgreSQL instance")]
    public async Task RunAll_WithoutApiKey_ReturnsUnauthorized()
    {
        // TODO: Use WebApplicationFactory<Program> to spin up test server
        // POST to /api/ingestion/run-all without X-Api-Key header
        await Task.CompletedTask;
    }
}
