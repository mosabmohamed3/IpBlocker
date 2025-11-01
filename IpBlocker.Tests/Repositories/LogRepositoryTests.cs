using FluentAssertions;
using IpBlocker.Helper;
using IpBlocker.Models;
using IpBlocker.Repositories;

namespace IpBlocker.Tests.Repositories;

public class LogRepositoryTests
{
    private readonly LogRepository _repository;

    public LogRepositoryTests()
    {
        _repository = new LogRepository();
    }

    [Fact]
    public void AddLog_WithValidLog_AddsLogSuccessfully()
    {
        // Arrange
        var log = new BlockedAttemptLog
        {
            IpAddress = "8.8.8.8",
            Timestamp = DateTime.UtcNow,
            CountryCode = "US",
            IsBlocked = true,
            UserAgent = "TestAgent"
        };

        // Act
        _repository.AddLog(log);

        // Assert
        var pagination = new Pagination { PageNumber = 1, PageSize = 10 };
        var logs = _repository.GetAllLogs(pagination);
        logs.Data.Should().Contain(x => x.IpAddress == "8.8.8.8");
    }

    [Fact]
    public void GetAllLogs_WithMultipleLogs_ReturnsAllLogs()
    {
        // Arrange
        var logs = new[]
        {
            new BlockedAttemptLog { IpAddress = "1.1.1.1", Timestamp = DateTime.UtcNow, CountryCode = "US", IsBlocked = true, UserAgent = "Agent1" },
            new BlockedAttemptLog { IpAddress = "2.2.2.2", Timestamp = DateTime.UtcNow, CountryCode = "GB", IsBlocked = false, UserAgent = "Agent2" },
            new BlockedAttemptLog { IpAddress = "3.3.3.3", Timestamp = DateTime.UtcNow, CountryCode = "EG", IsBlocked = true, UserAgent = "Agent3" }
        };

        foreach (var log in logs)
        {
            _repository.AddLog(log);
        }

        var pagination = new Pagination { PageNumber = 1, PageSize = 10 };

        // Act
        var result = _repository.GetAllLogs(pagination);

        // Assert
        result.Should().NotBeNull();
        result.Data.Count.Should().BeGreaterThanOrEqualTo(3);
        result.TotalCount.Should().BeGreaterThanOrEqualTo(3);
    }

    [Fact]
    public void GetAllLogs_WithPagination_ReturnsPaginatedResults()
    {
        // Arrange
        for (int i = 0; i < 25; i++)
        {
            var log = new BlockedAttemptLog
            {
                IpAddress = $"1.1.1.{i}",
                Timestamp = DateTime.UtcNow,
                CountryCode = "US",
                IsBlocked = i % 2 == 0,
                UserAgent = $"Agent{i}"
            };
            _repository.AddLog(log);
        }

        var pagination = new Pagination { PageNumber = 1, PageSize = 10 };

        // Act
        var result = _repository.GetAllLogs(pagination);

        // Assert
        result.Should().NotBeNull();
        result.Data.Count.Should().BeLessThanOrEqualTo(10);
        result.TotalCount.Should().BeGreaterThanOrEqualTo(25);
    }

    [Fact]
    public void GetAllLogs_WithSecondPage_ReturnsSecondPageResults()
    {
        // Arrange
        for (int i = 0; i < 25; i++)
        {
            var log = new BlockedAttemptLog
            {
                IpAddress = $"1.1.1.{i}",
                Timestamp = DateTime.UtcNow,
                CountryCode = "US",
                IsBlocked = false,
                UserAgent = $"Agent{i}"
            };
            _repository.AddLog(log);
        }

        var pagination = new Pagination { PageNumber = 2, PageSize = 10 };

        // Act
        var result = _repository.GetAllLogs(pagination);

        // Assert
        result.Should().NotBeNull();
        result.Data.Count.Should().BeLessThanOrEqualTo(10);
        result.TotalCount.Should().BeGreaterThanOrEqualTo(25);
    }

    [Fact]
    public void AddLog_WithNullFields_HandlesGracefully()
    {
        // Arrange
        var log = new BlockedAttemptLog
        {
            IpAddress = null!,
            Timestamp = DateTime.UtcNow,
            CountryCode = null!,
            IsBlocked = false,
            UserAgent = null!
        };

        // Act & Assert
        _repository.Invoking(r => r.AddLog(log)).Should().NotThrow();
    }
}
