using AppStoreAnalytics.Application.DTOs;
using AppStoreAnalytics.Application.Interfaces;
using AppStoreAnalytics.Application.Services;
using AppStoreAnalytics.Domain.Entities;
using AppStoreAnalytics.Domain.Enums;
using AppStoreAnalytics.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace AppStoreAnalytics.UnitTests.Services;

public class IngestionOrchestratorTests
{
    private readonly Mock<IRepository<App>> _appRepoMock = new();
    private readonly Mock<IRepository<IngestionLog>> _logRepoMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<ILogger<IngestionOrchestrator>> _loggerMock = new();

    private IngestionOrchestrator CreateOrchestrator(params IIngestionService[] services)
    {
        return new IngestionOrchestrator(
            services,
            _appRepoMock.Object,
            _logRepoMock.Object,
            _unitOfWorkMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task RunAllAsync_WithNoApps_DoesNotCallIngestionServices()
    {
        _appRepoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<App>());

        var serviceMock = new Mock<IIngestionService>();
        var orchestrator = CreateOrchestrator(serviceMock.Object);

        await orchestrator.RunAllAsync();

        serviceMock.Verify(s => s.IngestAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RunAllAsync_WithApps_CallsEachIngestionService()
    {
        var apps = new List<App>
        {
            new() { Id = 1, Name = "TestApp", BundleId = "com.test.app" }
        };
        _appRepoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(apps);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var googleMock = new Mock<IIngestionService>();
        googleMock.Setup(s => s.StoreType).Returns(StoreType.GooglePlay);
        googleMock.Setup(s => s.IngestAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new IngestionResultDto(StoreType.GooglePlay, 10, true));

        var appleMock = new Mock<IIngestionService>();
        appleMock.Setup(s => s.StoreType).Returns(StoreType.Apple);
        appleMock.Setup(s => s.IngestAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new IngestionResultDto(StoreType.Apple, 5, true));

        var orchestrator = CreateOrchestrator(googleMock.Object, appleMock.Object);

        await orchestrator.RunAllAsync();

        googleMock.Verify(s => s.IngestAsync(1, It.IsAny<CancellationToken>()), Times.Once);
        appleMock.Verify(s => s.IngestAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RunAllAsync_WhenServiceFails_ContinuesWithOtherServices()
    {
        var apps = new List<App>
        {
            new() { Id = 1, Name = "TestApp", BundleId = "com.test.app" }
        };
        _appRepoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(apps);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var failingMock = new Mock<IIngestionService>();
        failingMock.Setup(s => s.StoreType).Returns(StoreType.GooglePlay);
        failingMock.Setup(s => s.IngestAsync(1, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("API error"));

        var successMock = new Mock<IIngestionService>();
        successMock.Setup(s => s.StoreType).Returns(StoreType.Apple);
        successMock.Setup(s => s.IngestAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new IngestionResultDto(StoreType.Apple, 3, true));

        var orchestrator = CreateOrchestrator(failingMock.Object, successMock.Object);

        await orchestrator.RunAllAsync();

        successMock.Verify(s => s.IngestAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RunForStoreAsync_WithInvalidStore_ThrowsInvalidOperationException()
    {
        var orchestrator = CreateOrchestrator();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => orchestrator.RunForStoreAsync(StoreType.GooglePlay, 1));
    }

    [Fact]
    public async Task RunForStoreAsync_WithValidStore_CallsCorrectService()
    {
        var googleMock = new Mock<IIngestionService>();
        googleMock.Setup(s => s.StoreType).Returns(StoreType.GooglePlay);
        googleMock.Setup(s => s.IngestAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new IngestionResultDto(StoreType.GooglePlay, 10, true));

        var orchestrator = CreateOrchestrator(googleMock.Object);

        await orchestrator.RunForStoreAsync(StoreType.GooglePlay, 1);

        googleMock.Verify(s => s.IngestAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }
}
