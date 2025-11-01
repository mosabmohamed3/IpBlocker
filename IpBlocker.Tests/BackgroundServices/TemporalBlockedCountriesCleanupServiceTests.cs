using FluentAssertions;
using IpBlocker.BackgroundServices;
using IpBlocker.Models.Entities;
using IpBlocker.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using System.Threading;

namespace IpBlocker.Tests.BackgroundServices;

public class TemporalBlockedCountriesCleanupServiceTests : IDisposable
{
    private readonly Mock<ILogger<TemporalBlockedCountriesCleanupService>> _loggerMock;
    private readonly Mock<IServiceScopeFactory> _serviceScopeFactoryMock;
    private readonly Mock<IServiceProvider> _serviceProviderMock;
    private readonly Mock<IServiceScope> _serviceScopeMock;
    private readonly Mock<ICountryRepository> _countryRepositoryMock;
    private TemporalBlockedCountriesCleanupService? _service;
    private CancellationTokenSource? _cancellationTokenSource;

    public TemporalBlockedCountriesCleanupServiceTests()
    {
        _loggerMock = new Mock<ILogger<TemporalBlockedCountriesCleanupService>>();
        _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
        _serviceProviderMock = new Mock<IServiceProvider>();
        _serviceScopeMock = new Mock<IServiceScope>();
        _countryRepositoryMock = new Mock<ICountryRepository>();

        _serviceScopeMock.Setup(x => x.ServiceProvider)
            .Returns(_serviceProviderMock.Object);
        _serviceScopeFactoryMock.Setup(x => x.CreateScope())
            .Returns(_serviceScopeMock.Object);
        _serviceProviderMock.Setup(x => x.GetService(typeof(ICountryRepository)))
            .Returns(_countryRepositoryMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WhenCalled_InvokesCleanupPeriodically()
    {
        // Arrange
        _countryRepositoryMock.Setup(x => x.RemoveExpiredTemporalBlocks())
            .Returns(0);

        _service = new TemporalBlockedCountriesCleanupService(
            _loggerMock.Object,
            _serviceScopeFactoryMock.Object);

        _cancellationTokenSource = new CancellationTokenSource();

        // Act - Start the service and wait a bit
        var task = _service.StartAsync(_cancellationTokenSource.Token);
        
        await Task.Delay(100); // Wait a bit for service to start
        
        // Cancel after short delay
        _cancellationTokenSource.Cancel();
        
        try
        {
            await task;
        }
        catch (OperationCanceledException)
        {
            // Expected
        }

        // Assert
        _serviceScopeFactoryMock.Verify(x => x.CreateScope(), Times.AtLeastOnce);
        _countryRepositoryMock.Verify(x => x.RemoveExpiredTemporalBlocks(), Times.AtLeastOnce);
    }

    [Fact]
    public async Task ExecuteAsync_WithExpiredBlocks_RemovesBlocks()
    {
        // Arrange
        _countryRepositoryMock.Setup(x => x.RemoveExpiredTemporalBlocks())
            .Returns(3);

        _service = new TemporalBlockedCountriesCleanupService(
            _loggerMock.Object,
            _serviceScopeFactoryMock.Object);

        _cancellationTokenSource = new CancellationTokenSource();

        // Act
        var task = _service.StartAsync(_cancellationTokenSource.Token);
        
        await Task.Delay(100);
        
        _cancellationTokenSource.Cancel();
        
        try
        {
            await task;
        }
        catch (OperationCanceledException)
        {
            // Expected
        }

        // Assert
        _countryRepositoryMock.Verify(x => x.RemoveExpiredTemporalBlocks(), Times.AtLeastOnce);
    }

    [Fact]
    public async Task ExecuteAsync_WithException_LogsError()
    {
        // Arrange
        _countryRepositoryMock.Setup(x => x.RemoveExpiredTemporalBlocks())
            .Throws(new Exception("Database error"));

        _service = new TemporalBlockedCountriesCleanupService(
            _loggerMock.Object,
            _serviceScopeFactoryMock.Object);

        _cancellationTokenSource = new CancellationTokenSource();

        // Act
        var task = _service.StartAsync(_cancellationTokenSource.Token);
        
        await Task.Delay(100);
        
        _cancellationTokenSource.Cancel();
        
        try
        {
            await task;
        }
        catch (OperationCanceledException)
        {
            // Expected
        }

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
            Times.AtLeastOnce);
    }

    public void Dispose()
    {
        _cancellationTokenSource?.Dispose();
    }
}
