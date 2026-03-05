using AppStoreAnalytics.Application.Interfaces;
using AppStoreAnalytics.Application.Services;
using AppStoreAnalytics.Domain.Entities;
using AppStoreAnalytics.Domain.Interfaces;
using AppStoreAnalytics.Infrastructure.ApiClients;
using Microsoft.Extensions.Logging;

namespace AppStoreAnalytics.Infrastructure.Services;

public class HuaweiAppGalleryIngestionService(
    HuaweiApiClient apiClient,
    IRepository<App> appRepository,
    IRepository<DailyInstall> installRepository,
    IRepository<Rating> ratingRepository,
    IRepository<Review> reviewRepository,
    IUnitOfWork unitOfWork,
    ILogger<HuaweiAppGalleryIngestionService> logger)
    : BaseIngestionService(apiClient, appRepository, installRepository, ratingRepository, reviewRepository, unitOfWork, logger);
