using AppStoreAnalytics.Application.DTOs;
using AppStoreAnalytics.Application.Interfaces;
using AppStoreAnalytics.Application.Services;
using AppStoreAnalytics.Domain.Entities;
using AppStoreAnalytics.Domain.Enums;
using AppStoreAnalytics.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace AppStoreAnalytics.UnitTests.Services;

public class BaseIngestionServiceTests
{
    private readonly Mock<IStoreApiClient> _apiClientMock = new();
    private readonly Mock<IRepository<App>> _appRepoMock = new();
    private readonly Mock<IRepository<DailyInstall>> _installRepoMock = new();
    private readonly Mock<IRepository<Rating>> _ratingRepoMock = new();
    private readonly Mock<IRepository<Review>> _reviewRepoMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<ILogger<TestIngestionService>> _loggerMock = new();

    private TestIngestionService CreateService()
    {
        return new TestIngestionService(
            _apiClientMock.Object,
            _appRepoMock.Object,
            _installRepoMock.Object,
            _ratingRepoMock.Object,
            _reviewRepoMock.Object,
            _unitOfWorkMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task IngestAsync_WhenAppNotFound_ReturnsFailure()
    {
        _appRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((App?)null);

        var service = CreateService();
        var result = await service.IngestAsync(999);

        Assert.False(result.Success);
        Assert.Contains("not found", result.ErrorMessage);
    }

    [Fact]
    public async Task IngestAsync_WithValidApp_FetchesAndStoresData()
    {
        var app = new App { Id = 1, Name = "Test", BundleId = "com.test" };
        _appRepoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(app);
        _apiClientMock.Setup(c => c.StoreType).Returns(StoreType.GooglePlay);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _apiClientMock.Setup(c => c.FetchDailyInstallsAsync(
                "com.test", It.IsAny<DateOnly>(), It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<DailyInstallPointDto>
            {
                new(today, 100),
                new(today.AddDays(-1), 80)
            });

        _apiClientMock.Setup(c => c.FetchRatingsAsync("com.test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RatingSummaryDto(StoreType.GooglePlay, 4.5, 1000, 10, 20, 50, 300, 620));

        _apiClientMock.Setup(c => c.FetchReviewsAsync("com.test", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ReviewDto>());

        _apiClientMock.Setup(c => c.FetchCountryBreakdownAsync(
                "com.test", It.IsAny<DateOnly>(), It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CountryBreakdownDto>());

        _reviewRepoMock.Setup(r => r.FindAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<Review, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Review>());

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var service = CreateService();
        var result = await service.IngestAsync(1);

        Assert.True(result.Success);
        Assert.Equal(3, result.RecordsProcessed); // 2 installs + 1 rating

        _installRepoMock.Verify(r => r.AddAsync(It.IsAny<DailyInstall>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        _ratingRepoMock.Verify(r => r.AddAsync(It.IsAny<Rating>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task IngestAsync_WhenApiFails_ReturnsFailureResult()
    {
        var app = new App { Id = 1, Name = "Test", BundleId = "com.test" };
        _appRepoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(app);
        _apiClientMock.Setup(c => c.StoreType).Returns(StoreType.GooglePlay);
        _apiClientMock.Setup(c => c.FetchDailyInstallsAsync(
                It.IsAny<string>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("Connection failed"));

        var service = CreateService();
        var result = await service.IngestAsync(1);

        Assert.False(result.Success);
        Assert.Contains("Connection failed", result.ErrorMessage);
    }

    // Concrete test implementation of the abstract base
    public class TestIngestionService(
        IStoreApiClient apiClient,
        IRepository<App> appRepository,
        IRepository<DailyInstall> installRepository,
        IRepository<Rating> ratingRepository,
        IRepository<Review> reviewRepository,
        IUnitOfWork unitOfWork,
        ILogger<TestIngestionService> logger)
        : BaseIngestionService(apiClient, appRepository, installRepository, ratingRepository, reviewRepository, unitOfWork, logger);
}
