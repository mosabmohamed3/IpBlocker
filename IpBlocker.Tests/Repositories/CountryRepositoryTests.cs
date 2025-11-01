using FluentAssertions;
using IpBlocker.Models.DTOs.Requests;
using IpBlocker.Models.DTOs.Responses;
using IpBlocker.Models.Entities;
using IpBlocker.Repositories;

namespace IpBlocker.Tests.Repositories;

public class CountryRepositoryTests
{
    private readonly CountryRepository _repository;

    public CountryRepositoryTests()
    {
        _repository = new CountryRepository();
    }

    [Fact]
    public void AddBlockedCountry_WithNewCountry_ReturnsTrue()
    {
        // Arrange
        var country = new BlockedCountry
        {
            CountryCode = "US",
            CountryName = "United States",
            BlockedAt = DateTime.UtcNow,
            IsTemporary = false
        };

        // Act
        var result = _repository.AddBlockedCountry(country);

        // Assert
        result.Should().BeTrue();
        _repository.IsCountryBlocked("US").Should().BeTrue();
    }

    [Fact]
    public void AddBlockedCountry_WithDuplicateCountry_ReturnsFalse()
    {
        // Arrange
        var country = new BlockedCountry
        {
            CountryCode = "EG",
            CountryName = "Egypt",
            BlockedAt = DateTime.UtcNow,
            IsTemporary = false
        };

        _repository.AddBlockedCountry(country);

        // Act
        var result = _repository.AddBlockedCountry(country);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void RemoveBlockedCountry_WithExistingCountry_ReturnsTrue()
    {
        // Arrange
        var country = new BlockedCountry
        {
            CountryCode = "GB",
            CountryName = "United Kingdom",
            BlockedAt = DateTime.UtcNow,
            IsTemporary = false
        };

        _repository.AddBlockedCountry(country);

        // Act
        var result = _repository.RemoveBlockedCountry("GB");

        // Assert
        result.Should().BeTrue();
        _repository.IsCountryBlocked("GB").Should().BeFalse();
    }

    [Fact]
    public void RemoveBlockedCountry_WithNonExistentCountry_ReturnsFalse()
    {
        // Act
        var result = _repository.RemoveBlockedCountry("XX");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsCountryBlocked_WithBlockedCountry_ReturnsTrue()
    {
        // Arrange
        var country = new BlockedCountry
        {
            CountryCode = "FR",
            CountryName = "France",
            BlockedAt = DateTime.UtcNow,
            IsTemporary = false
        };

        _repository.AddBlockedCountry(country);

        // Act
        var result = _repository.IsCountryBlocked("FR");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsCountryBlocked_WithNonBlockedCountry_ReturnsFalse()
    {
        // Act
        var result = _repository.IsCountryBlocked("DE");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsCountryBlocked_WithCaseInsensitive_ReturnsCorrect()
    {
        // Arrange
        var country = new BlockedCountry
        {
            CountryCode = "IT",
            CountryName = "Italy",
            BlockedAt = DateTime.UtcNow,
            IsTemporary = false
        };

        _repository.AddBlockedCountry(country);

        // Act & Assert
        _repository.IsCountryBlocked("it").Should().BeTrue();
        _repository.IsCountryBlocked("IT").Should().BeTrue();
        _repository.IsCountryBlocked("It").Should().BeTrue();
    }

    [Fact]
    public void IsCountryBlocked_WithExpiredTemporaryBlock_ReturnsFalse()
    {
        // Arrange
        var country = new BlockedCountry
        {
            CountryCode = "ES",
            CountryName = "Spain",
            BlockedAt = DateTime.UtcNow.AddMinutes(-10),
            IsTemporary = true,
            ExpiresAt = DateTime.UtcNow.AddMinutes(-5)
        };

        _repository.AddBlockedCountry(country);

        // Act
        var result = _repository.IsCountryBlocked("ES");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsCountryBlocked_WithActiveTemporaryBlock_ReturnsTrue()
    {
        // Arrange
        var country = new BlockedCountry
        {
            CountryCode = "CN",
            CountryName = "China",
            BlockedAt = DateTime.UtcNow,
            IsTemporary = true,
            ExpiresAt = DateTime.UtcNow.AddMinutes(10)
        };

        _repository.AddBlockedCountry(country);

        // Act
        var result = _repository.IsCountryBlocked("CN");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void GetBlockedCountry_WithExistingCountry_ReturnsCountry()
    {
        // Arrange
        var country = new BlockedCountry
        {
            CountryCode = "JP",
            CountryName = "Japan",
            BlockedAt = DateTime.UtcNow,
            IsTemporary = false
        };

        _repository.AddBlockedCountry(country);

        // Act
        var result = _repository.GetBlockedCountry("JP");

        // Assert
        result.Should().NotBeNull();
        result!.CountryCode.Should().Be("JP");
        result.CountryName.Should().Be("Japan");
    }

    [Fact]
    public void GetBlockedCountry_WithNonExistentCountry_ReturnsNull()
    {
        // Act
        var result = _repository.GetBlockedCountry("XX");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void GetAllBlockedCountries_WithNoFilter_ReturnsAllCountries()
    {
        // Arrange
        var countries = new[]
        {
            new BlockedCountry { CountryCode = "US", CountryName = "United States", BlockedAt = DateTime.UtcNow, IsTemporary = false },
            new BlockedCountry { CountryCode = "GB", CountryName = "United Kingdom", BlockedAt = DateTime.UtcNow, IsTemporary = false },
            new BlockedCountry { CountryCode = "EG", CountryName = "Egypt", BlockedAt = DateTime.UtcNow, IsTemporary = false }
        };

        foreach (var country in countries)
        {
            _repository.AddBlockedCountry(country);
        }

        var filter = new GetAllBlockedCountriesFilter { Filter = string.Empty, PageNumber = 1, PageSize = 10 };

        // Act
        var result = _repository.GetAllBlockedCountries(filter);

        // Assert
        result.Should().NotBeNull();
        result.Data.Count.Should().BeGreaterThanOrEqualTo(3);
    }

    [Fact]
    public void GetAllBlockedCountries_WithFilter_ReturnsFilteredCountries()
    {
        // Arrange
        var countries = new[]
        {
            new BlockedCountry { CountryCode = "US", CountryName = "United States", BlockedAt = DateTime.UtcNow, IsTemporary = false },
            new BlockedCountry { CountryCode = "GB", CountryName = "United Kingdom", BlockedAt = DateTime.UtcNow, IsTemporary = false },
            new BlockedCountry { CountryCode = "EG", CountryName = "Egypt", BlockedAt = DateTime.UtcNow, IsTemporary = false }
        };

        foreach (var country in countries)
        {
            _repository.AddBlockedCountry(country);
        }

        var filter = new GetAllBlockedCountriesFilter { Filter = "United", PageNumber = 1, PageSize = 10 };

        // Act
        var result = _repository.GetAllBlockedCountries(filter);

        // Assert
        result.Should().NotBeNull();
        result.Data.Count.Should().BeGreaterThanOrEqualTo(2);
        result.Data.All(x => x.CountryName.Contains("United", StringComparison.OrdinalIgnoreCase)).Should().BeTrue();
    }

    [Fact]
    public void GetAllBlockedCountries_WithPagination_ReturnsPaginatedResults()
    {
        // Arrange
        for (int i = 0; i < 15; i++)
        {
            var country = new BlockedCountry
            {
                CountryCode = $"XX{i}",
                CountryName = $"Country {i}",
                BlockedAt = DateTime.UtcNow,
                IsTemporary = false
            };
            _repository.AddBlockedCountry(country);
        }

        var filter = new GetAllBlockedCountriesFilter { Filter = string.Empty, PageNumber = 1, PageSize = 10 };

        // Act
        var result = _repository.GetAllBlockedCountries(filter);

        // Assert
        result.Should().NotBeNull();
        result.Data.Count.Should().BeLessThanOrEqualTo(10);
        result.TotalCount.Should().BeGreaterThanOrEqualTo(15);
    }

    [Fact]
    public void GetExpiredTemporalBlocks_WithExpiredBlocks_ReturnsExpiredBlocks()
    {
        // Arrange
        var expiredCountry = new BlockedCountry
        {
            CountryCode = "RU",
            CountryName = "Russia",
            BlockedAt = DateTime.UtcNow.AddMinutes(-10),
            IsTemporary = true,
            ExpiresAt = DateTime.UtcNow.AddMinutes(-5)
        };

        var activeCountry = new BlockedCountry
        {
            CountryCode = "PK",
            CountryName = "Pakistan",
            BlockedAt = DateTime.UtcNow,
            IsTemporary = true,
            ExpiresAt = DateTime.UtcNow.AddMinutes(10)
        };

        _repository.AddBlockedCountry(expiredCountry);
        _repository.AddBlockedCountry(activeCountry);

        // Act
        var result = _repository.GetExpiredTemporalBlocks();

        // Assert
        result.Should().NotBeNull();
        result.Count.Should().BeGreaterThanOrEqualTo(1);
        result.Any(x => x.CountryCode == "RU").Should().BeTrue();
    }

    [Fact]
    public void RemoveExpiredTemporalBlocks_WithExpiredBlocks_RemovesAndReturnsCount()
    {
        // Arrange
        var expiredCountry = new BlockedCountry
        {
            CountryCode = "TR",
            CountryName = "Turkey",
            BlockedAt = DateTime.UtcNow.AddMinutes(-10),
            IsTemporary = true,
            ExpiresAt = DateTime.UtcNow.AddMinutes(-5)
        };

        _repository.AddBlockedCountry(expiredCountry);

        // Act
        var result = _repository.RemoveExpiredTemporalBlocks();

        // Assert
        result.Should().BeGreaterThan(0);
        _repository.IsCountryBlocked("TR").Should().BeFalse();
    }
}
