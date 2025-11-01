using FluentAssertions;
using IpBlocker.Controllers;
using IpBlocker.Interfaces;
using IpBlocker.Models.DTOs.Requests;
using IpBlocker.Models.Entities;
using IpBlocker.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace IpBlocker.Tests.Controllers;

public class CountriesControllerTests
{
    private readonly Mock<ICountryRepository> _countryRepositoryMock;
    private readonly Mock<ICountryService> _countryServiceMock;
    private readonly CountriesController _controller;

    public CountriesControllerTests()
    {
        _countryRepositoryMock = new Mock<ICountryRepository>();
        _countryServiceMock = new Mock<ICountryService>();

        _controller = new CountriesController(
            _countryRepositoryMock.Object,
            _countryServiceMock.Object);
    }

    [Fact]
    public void BlockCountry_WithValidCountryCode_ReturnsCreated()
    {
        // Arrange
        var request = new BlockCountryRequest { CountryCode = "US" };
        _countryRepositoryMock.Setup(x => x.IsCountryBlocked("US"))
            .Returns(false);
        _countryServiceMock.Setup(x => x.GetCountryName("US"))
            .Returns("United States");
        _countryRepositoryMock.Setup(x => x.AddBlockedCountry(It.IsAny<BlockedCountry>()))
            .Returns(true);

        // Act
        var result = _controller.BlockCountry(request);

        // Assert
        result.Should().BeOfType<StatusCodeResult>();
        var statusResult = result as StatusCodeResult;
        statusResult!.StatusCode.Should().Be(201);
        _countryRepositoryMock.Verify(x => x.AddBlockedCountry(It.Is<BlockedCountry>(
            c => c.CountryCode == "US" && c.CountryName == "United States" && !c.IsTemporary)), Times.Once);
    }

    [Fact]
    public void BlockCountry_WithInvalidCountryCode_ReturnsBadRequest()
    {
        // Arrange
        var request = new BlockCountryRequest { CountryCode = "X" };

        // Act
        var result = _controller.BlockCountry(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public void BlockCountry_WithAlreadyBlockedCountry_ReturnsConflict()
    {
        // Arrange
        var request = new BlockCountryRequest { CountryCode = "US" };
        _countryRepositoryMock.Setup(x => x.IsCountryBlocked("US"))
            .Returns(true);

        // Act
        var result = _controller.BlockCountry(request);

        // Assert
        result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public void BlockCountry_WithEmptyCountryCode_ReturnsBadRequest()
    {
        // Arrange
        var request = new BlockCountryRequest { CountryCode = string.Empty };

        // Act
        var result = _controller.BlockCountry(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public void UnblockCountry_WithExistingCountry_ReturnsOk()
    {
        // Arrange
        var countryCode = "US";
        _countryRepositoryMock.Setup(x => x.IsCountryBlocked(countryCode))
            .Returns(true);
        _countryRepositoryMock.Setup(x => x.RemoveBlockedCountry(countryCode))
            .Returns(true);

        // Act
        var result = _controller.UnblockCountry(countryCode);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        _countryRepositoryMock.Verify(x => x.RemoveBlockedCountry(countryCode), Times.Once);
    }

    [Fact]
    public void UnblockCountry_WithNonExistentCountry_ReturnsNotFound()
    {
        // Arrange
        var countryCode = "XX";
        _countryRepositoryMock.Setup(x => x.IsCountryBlocked(countryCode))
            .Returns(false);

        // Act
        var result = _controller.UnblockCountry(countryCode);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public void UnblockCountry_WithEmptyCountryCode_ReturnsBadRequest()
    {
        // Arrange
        var countryCode = string.Empty;

        // Act
        var result = _controller.UnblockCountry(countryCode);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public void GetBlockedCountries_WithNoFilter_ReturnsAllCountries()
    {
        // Arrange
        var filterObj = new GetAllBlockedCountriesFilter { Filter = null, PageNumber = 1, PageSize = 10 };
        var expectedResponse = new IpBlocker.Helper.PaginatedResponse<IpBlocker.Models.DTOs.Responses.BlockedCountryDto>(
            new List<IpBlocker.Models.DTOs.Responses.BlockedCountryDto>(),
            0);

        _countryRepositoryMock.Setup(x => x.GetAllBlockedCountries(It.Is<GetAllBlockedCountriesFilter>(
            f => f.Filter == null && f.PageNumber == 1 && f.PageSize == 10)))
            .Returns(expectedResponse);

        // Act
        var result = _controller.GetBlockedCountries(null, 1, 10);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public void TemporalBlockCountry_WithValidRequest_ReturnsCreated()
    {
        // Arrange
        var request = new TemporalBlockRequest { CountryCode = "US", DurationMinutes = 60 };
        _countryRepositoryMock.Setup(x => x.GetBlockedCountry("US"))
            .Returns((BlockedCountry?)null);
        _countryServiceMock.Setup(x => x.GetCountryName("US"))
            .Returns("United States");
        _countryRepositoryMock.Setup(x => x.AddBlockedCountry(It.IsAny<BlockedCountry>()))
            .Returns(true);

        // Act
        var result = _controller.TemporalBlockCountry(request);

        // Assert
        result.Should().BeOfType<StatusCodeResult>();
        var statusResult = result as StatusCodeResult;
        statusResult!.StatusCode.Should().Be(201);
        _countryRepositoryMock.Verify(x => x.AddBlockedCountry(It.Is<BlockedCountry>(
            c => c.CountryCode == "US" && c.IsTemporary == true && c.ExpiresAt.HasValue)), Times.Once);
    }

    [Fact]
    public void TemporalBlockCountry_WithInvalidDuration_ReturnsBadRequest()
    {
        // Arrange
        var request = new TemporalBlockRequest { CountryCode = "US", DurationMinutes = 0 };

        // Act
        var result = _controller.TemporalBlockCountry(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public void TemporalBlockCountry_WithExcessiveDuration_ReturnsBadRequest()
    {
        // Arrange
        var request = new TemporalBlockRequest { CountryCode = "US", DurationMinutes = 2000 };

        // Act
        var result = _controller.TemporalBlockCountry(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public void TemporalBlockCountry_WithAlreadyTemporarilyBlocked_ReturnsConflict()
    {
        // Arrange
        var request = new TemporalBlockRequest { CountryCode = "US", DurationMinutes = 60 };
        var existingBlock = new BlockedCountry
        {
            CountryCode = "US",
            CountryName = "United States",
            BlockedAt = DateTime.UtcNow,
            IsTemporary = true,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30)
        };

        _countryRepositoryMock.Setup(x => x.GetBlockedCountry("US"))
            .Returns(existingBlock);

        // Act
        var result = _controller.TemporalBlockCountry(request);

        // Assert
        result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public void TemporalBlockCountry_WithPermanentlyBlocked_ReturnsConflict()
    {
        // Arrange
        var request = new TemporalBlockRequest { CountryCode = "US", DurationMinutes = 60 };
        var existingBlock = new BlockedCountry
        {
            CountryCode = "US",
            CountryName = "United States",
            BlockedAt = DateTime.UtcNow,
            IsTemporary = false
        };

        _countryRepositoryMock.Setup(x => x.GetBlockedCountry("US"))
            .Returns(existingBlock);

        // Act
        var result = _controller.TemporalBlockCountry(request);

        // Assert
        result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public void TemporalBlockCountry_WithInvalidCountryCode_ReturnsBadRequest()
    {
        // Arrange
        var request = new TemporalBlockRequest { CountryCode = "X", DurationMinutes = 60 };

        // Act
        var result = _controller.TemporalBlockCountry(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }
}
