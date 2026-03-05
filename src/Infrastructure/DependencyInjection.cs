using AppStoreAnalytics.Application.Interfaces;
using AppStoreAnalytics.Domain.Interfaces;
using AppStoreAnalytics.Infrastructure.ApiClients;
using AppStoreAnalytics.Infrastructure.Configuration;
using AppStoreAnalytics.Infrastructure.Data;
using AppStoreAnalytics.Infrastructure.Jobs;
using AppStoreAnalytics.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace AppStoreAnalytics.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        // Configuration
        services.Configure<AppStoreCredentials>(
            configuration.GetSection("AppStoreCredentials"));
        services.Configure<IngestionApiKeySettings>(
            configuration.GetSection("IngestionApiKey"));

        // Database
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // HTTP clients for store APIs
        services.AddHttpClient<GooglePlayApiClient>();
        services.AddHttpClient<AppleStoreApiClient>();
        services.AddHttpClient<HuaweiApiClient>();

        // Store API clients (as interface)
        services.AddScoped<IStoreApiClient, GooglePlayApiClient>();
        services.AddScoped<IStoreApiClient, AppleStoreApiClient>();
        services.AddScoped<IStoreApiClient, HuaweiApiClient>();

        // Ingestion services
        services.AddScoped<IIngestionService, GooglePlayIngestionService>();
        services.AddScoped<IIngestionService, AppleStoreIngestionService>();
        services.AddScoped<IIngestionService, HuaweiAppGalleryIngestionService>();

        // Quartz background jobs
        services.AddQuartz(q =>
        {
            var jobKey = new JobKey("DailyIngestionJob");
            q.AddJob<DailyIngestionJob>(opts => opts.WithIdentity(jobKey));
            q.AddTrigger(opts => opts
                .ForJob(jobKey)
                .WithIdentity("DailyIngestionTrigger")
                .WithCronSchedule("0 0 2 * * ?"));  // Run daily at 2:00 AM UTC
        });

        services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        return services;
    }
}
