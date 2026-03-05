using AppStoreAnalytics.Application.Interfaces;
using AppStoreAnalytics.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AppStoreAnalytics.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IngestionOrchestrator>();
        return services;
    }
}
