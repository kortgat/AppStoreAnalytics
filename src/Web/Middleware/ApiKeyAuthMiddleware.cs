using AppStoreAnalytics.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace AppStoreAnalytics.Web.Middleware;

public class ApiKeyAuthMiddleware(
    RequestDelegate next,
    IOptions<IngestionApiKeySettings> settings)
{
    private const string ApiKeyHeaderName = "X-Api-Key";
    private readonly string _apiKey = settings.Value.ApiKey;

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey)
                || !string.Equals(extractedApiKey, _apiKey, StringComparison.Ordinal))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { error = "Invalid or missing API key" });
                return;
            }
        }

        await next(context);
    }
}
