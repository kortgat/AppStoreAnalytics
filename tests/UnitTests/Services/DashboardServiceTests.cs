using AppStoreAnalytics.Application.DTOs;
using AppStoreAnalytics.Application.Interfaces;
using AppStoreAnalytics.Application.Services;
using AppStoreAnalytics.Domain.Entities;
using AppStoreAnalytics.Domain.Enums;
using AppStoreAnalytics.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace AppStoreAnalytics.UnitTests.Services;

public class DashboardServiceTests
{
    private readonly Mock<IRepository<DailyInstall>> _installRepoMock = new();
    private readonly Mock<IRepository<Rating>> _ratingRepoMock = new();
    private readonly Mock<IRepository<Review>> _reviewRepoMock = new();
    private readonly Mock<ILogger<DashboardService>> _loggerMock = new();

    private DashboardService CreateService()
    {
        return new DashboardService(
            _installRepoMock.Object,
            _ratingRepoMock.Object,
            _reviewRepoMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task GetDashboardAsync_WithNoData_ReturnsEmptyViewModel()
    {
        _installRepoMock
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<DailyInstall, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<DailyInstall>());
        _ratingRepoMock
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Rating, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Rating>());
        _reviewRepoMock
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Review, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Review>());

        var service = CreateService();
        var result = await service.GetDashboardAsync(1);

        Assert.Equal(0, result.TotalInstalls);
        Assert.Empty(result.InstallsByStore);
        Assert.Empty(result.CombinedDailyInstalls);
        Assert.Empty(result.RatingsByStore);
        Assert.Empty(result.RecentReviews);
        Assert.Empty(result.CountryBreakdowns);
    }

    [Fact]
    public async Task GetDashboardAsync_WithInstalls_SumsCorrectly()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var installs = new List<DailyInstall>
        {
            new() { AppId = 1, StoreType = StoreType.GooglePlay, Date = today, InstallCount = 100 },
            new() { AppId = 1, StoreType = StoreType.GooglePlay, Date = today.AddDays(-1), InstallCount = 200 },
            new() { AppId = 1, StoreType = StoreType.Apple, Date = today, InstallCount = 50 }
        };

        _installRepoMock
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<DailyInstall, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(installs);
        _ratingRepoMock
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Rating, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Rating>());
        _reviewRepoMock
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Review, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Review>());

        var service = CreateService();
        var result = await service.GetDashboardAsync(1);

        Assert.Equal(350, result.TotalInstalls);
        Assert.Equal(2, result.InstallsByStore.Count);
    }

    [Fact]
    public async Task GetReviewsAsync_ReturnsPaginatedResults()
    {
        var reviews = Enumerable.Range(1, 30).Select(i => new Review
        {
            Id = i,
            AppId = 1,
            StoreType = StoreType.GooglePlay,
            ExternalReviewId = $"ext-{i}",
            AuthorName = $"Author {i}",
            StarRating = (i % 5) + 1,
            Body = $"Review body {i}",
            ReviewDate = DateTime.UtcNow.AddHours(-i)
        }).ToList();

        _reviewRepoMock
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Review, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(reviews);

        var service = CreateService();
        var page1 = await service.GetReviewsAsync(1, 1, 20);
        var page2 = await service.GetReviewsAsync(1, 2, 20);

        Assert.Equal(20, page1.Count);
        Assert.Equal(10, page2.Count);
    }

    [Fact]
    public async Task GetDashboardAsync_WithRatings_ReturnsLatestPerStore()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var ratings = new List<Rating>
        {
            new() { AppId = 1, StoreType = StoreType.GooglePlay, Date = today.AddDays(-1), AverageRating = 4.0, TotalRatings = 100, OneStar = 5, TwoStar = 5, ThreeStar = 10, FourStar = 30, FiveStar = 50 },
            new() { AppId = 1, StoreType = StoreType.GooglePlay, Date = today, AverageRating = 4.2, TotalRatings = 110, OneStar = 5, TwoStar = 5, ThreeStar = 10, FourStar = 30, FiveStar = 60 },
        };

        _installRepoMock
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<DailyInstall, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<DailyInstall>());
        _ratingRepoMock
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Rating, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ratings);
        _reviewRepoMock
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Review, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Review>());

        var service = CreateService();
        var result = await service.GetDashboardAsync(1);

        Assert.Single(result.RatingsByStore);
        Assert.Equal(4.2, result.RatingsByStore[0].AverageRating);
    }
}
