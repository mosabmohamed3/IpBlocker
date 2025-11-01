using IpBlocker.Repositories;

namespace IpBlocker.BackgroundServices;

public class TemporalBlockedCountriesCleanupService(
    ILogger<TemporalBlockedCountriesCleanupService> logger,
    IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    private readonly ILogger<TemporalBlockedCountriesCleanupService> _logger = logger;
    private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Temporal Block Cleanup Service started. Running every {Interval} minutes.", _interval.TotalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupExpiredBlocksAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while cleaning up expired temporal blocks.");
            }

            await Task.Delay(_interval, stoppingToken);
        }

        _logger.LogInformation("Temporal Block Cleanup Service stopped.");
    }

    private Task CleanupExpiredBlocksAsync()
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var countryRepository = scope.ServiceProvider.GetRequiredService<ICountryRepository>();

        var removedCount = countryRepository.RemoveExpiredTemporalBlocks();

        if (removedCount > 0)
        {
            _logger.LogInformation("Removed {Count} expired temporal blocks at {Time}", removedCount, DateTime.UtcNow);
        }

        return Task.CompletedTask;
    }
}