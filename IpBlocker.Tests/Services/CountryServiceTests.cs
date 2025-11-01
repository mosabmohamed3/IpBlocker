using FluentAssertions;
using IpBlocker.Services;

namespace IpBlocker.Tests.Services;

public class CountryServiceTests
{
    private readonly CountryService _service;

    public CountryServiceTests()
    {
        _service = new CountryService();
    }

    [Fact]
    public void GetCountryName_WithValidCountryCode_ReturnsCountryName()
    {
        // Arrange
        var countryCode = "US";

        // Act
        var result = _service.GetCountryName(countryCode);

        // Assert
        result.Should().Be("United States");
    }

    [Fact]
    public void GetCountryName_WithLowerCaseCountryCode_ReturnsCountryName()
    {
        // Arrange
        var countryCode = "eg";

        // Act
        var result = _service.GetCountryName(countryCode);

        // Assert
        result.Should().Be("Egypt");
    }

    [Fact]
    public void GetCountryName_WithUnknownCountryCode_ReturnsCountryCode()
    {
        // Arrange
        var countryCode = "XX";

        // Act
        var result = _service.GetCountryName(countryCode);

        // Assert
        result.Should().Be(countryCode);
    }

    [Fact]
    public void GetCountryName_WithEmptyString_ReturnsUnknown()
    {
        // Arrange
        var countryCode = string.Empty;

        // Act
        var result = _service.GetCountryName(countryCode);

        // Assert
        result.Should().Be("Unknown");
    }

    [Fact]
    public void GetCountryName_WithNull_ReturnsUnknown()
    {
        // Arrange
        string? countryCode = null;

        // Act
        var result = _service.GetCountryName(countryCode!);

        // Assert
        result.Should().Be("Unknown");
    }

    [Theory]
    [InlineData("GB", "United Kingdom")]
    [InlineData("CA", "Canada")]
    [InlineData("FR", "France")]
    [InlineData("DE", "Germany")]
    public void GetCountryName_WithMultipleCountryCodes_ReturnsCorrectNames(string code, string expectedName)
    {
        // Act
        var result = _service.GetCountryName(code);

        // Assert
        result.Should().Be(expectedName);
    }
}
