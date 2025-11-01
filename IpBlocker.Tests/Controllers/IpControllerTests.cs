using FluentAssertions;
using IpBlocker.Controllers;
using IpBlocker.Helper;
using IpBlocker.Interfaces;
using IpBlocker.Models;
using IpBlocker.Models.DTOs.Responses;
using IpBlocker.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace IpBlocker.Tests.Controllers;

public class IpControllerTests
{
    private readonly Mock<IGeoLocationService> _geoLocationServiceMock;
    private readonly Mock<IClientIPService> _clientIPServiceMock;
    private readonly Mock<ICountryRepository> _countryRepositoryMock;
    private readonly Mock<ILogRepository> _logRepositoryMock;
    private readonly IpController _controller;

    public IpControllerTests()
    {
        _geoLocationServiceMock = new Mock<IGeoLocationService>();
        _clientIPServiceMock = new Mock<IClientIPService>();
        _countryRepositoryMock = new Mock<ICountryRepository>();
        _logRepositoryMock = new Mock<ILogRepository>();

        _controller = new IpController(
            _geoLocationServiceMock.Object,
            _clientIPServiceMock.Object,
            _countryRepositoryMock.Object,
            _logRepositoryMock.Object);
    }

    [Fact]
    public async Task LookupIp_WithValidIP_ReturnsOk()
    {
        // Arrange
        var ipAddress = "8.8.8.8";
        var expectedResponse = new GeoLocationResponse
        {
            Ip = ipAddress,
            CountryCode = "US",
            CountryName = "United States",
            City = "Mountain View",
            Region = "California",
            Org = "Google LLC"
        };

        _clientIPServiceMock.Setup(x => x.IsValidIP(ipAddress))
            .Returns(true);
        _geoLocationServiceMock.Setup(x => x.GetLocationByIpAsync(ipAddress))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.LookupIp(ipAddress);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(expectedResponse);
    }

    [Fact]
    public async Task LookupIp_WithoutIP_UsesClientIP()
    {
        // Arrange
        var clientIP = "1.2.3.4";
        var expectedResponse = new GeoLocationResponse
        {
            Ip = clientIP,
            CountryCode = "US",
            CountryName = "United States"
        };

        _clientIPServiceMock.Setup(x => x.GetClientIP())
            .Returns(clientIP);
        _clientIPServiceMock.Setup(x => x.IsValidIP(clientIP))
            .Returns(true);
        _geoLocationServiceMock.Setup(x => x.GetLocationByIpAsync(clientIP))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.LookupIp(null);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        _geoLocationServiceMock.Verify(x => x.GetLocationByIpAsync(clientIP), Times.Once);
    }

    [Fact]
    public async Task LookupIp_WithInvalidIP_ReturnsBadRequest()
    {
        // Arrange
        var invalidIP = "invalid-ip";

        _clientIPServiceMock.Setup(x => x.IsValidIP(invalidIP))
            .Returns(false);

        // Act
        var result = await _controller.LookupIp(invalidIP);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = result as BadRequestObjectResult;
        badRequest!.Value.Should().NotBeNull();
    }

    [Fact]
    public async Task LookupIp_WithNullLocation_ReturnsNotFound()
    {
        // Arrange
        var ipAddress = "8.8.8.8";

        _clientIPServiceMock.Setup(x => x.IsValidIP(ipAddress))
            .Returns(true);
        _geoLocationServiceMock.Setup(x => x.GetLocationByIpAsync(ipAddress))
            .ReturnsAsync((GeoLocationResponse?)null);

        // Act
        var result = await _controller.LookupIp(ipAddress);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task LookupIp_WithException_ReturnsInternalServerError()
    {
        // Arrange
        var ipAddress = "8.8.8.8";

        _clientIPServiceMock.Setup(x => x.IsValidIP(ipAddress))
            .Returns(true);
        _geoLocationServiceMock.Setup(x => x.GetLocationByIpAsync(ipAddress))
            .ThrowsAsync(new Exception("API Error"));

        // Act
        var result = await _controller.LookupIp(ipAddress);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task CheckBlock_WithBlockedCountry_ReturnsAccessDenied()
    {
        // Arrange
        var ipAddress = "8.8.8.8";
        var userAgent = "TestAgent";
        var location = new GeoLocationResponse
        {
            Ip = ipAddress,
            CountryCode = "US",
            CountryName = "United States"
        };

        _clientIPServiceMock.Setup(x => x.GetClientIP())
            .Returns(ipAddress);
        _clientIPServiceMock.Setup(x => x.IsValidIP(ipAddress))
            .Returns(true);
        _clientIPServiceMock.Setup(x => x.GetUserAgent())
            .Returns(userAgent);
        _geoLocationServiceMock.Setup(x => x.GetLocationByIpAsync(ipAddress))
            .ReturnsAsync(location);
        _countryRepositoryMock.Setup(x => x.IsCountryBlocked("US"))
            .Returns(true);

        // Act
        var result = await _controller.CheckBlock();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        var message = okResult!.Value?.ToString();
        message.Should().Contain("Access denied");
        _logRepositoryMock.Verify(x => x.AddLog(It.Is<BlockedAttemptLog>(
            log => log.IsBlocked == true && log.CountryCode == "US")), Times.Once);
    }

    [Fact]
    public async Task CheckBlock_WithAllowedCountry_ReturnsAccessAllowed()
    {
        // Arrange
        var ipAddress = "8.8.8.8";
        var userAgent = "TestAgent";
        var location = new GeoLocationResponse
        {
            Ip = ipAddress,
            CountryCode = "EG",
            CountryName = "Egypt"
        };

        _clientIPServiceMock.Setup(x => x.GetClientIP())
            .Returns(ipAddress);
        _clientIPServiceMock.Setup(x => x.IsValidIP(ipAddress))
            .Returns(true);
        _clientIPServiceMock.Setup(x => x.GetUserAgent())
            .Returns(userAgent);
        _geoLocationServiceMock.Setup(x => x.GetLocationByIpAsync(ipAddress))
            .ReturnsAsync(location);
        _countryRepositoryMock.Setup(x => x.IsCountryBlocked("EG"))
            .Returns(false);

        // Act
        var result = await _controller.CheckBlock();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        var message = okResult!.Value?.ToString();
        message.Should().Be("Access allowed");
        _logRepositoryMock.Verify(x => x.AddLog(It.Is<BlockedAttemptLog>(
            log => log.IsBlocked == false)), Times.Once);
    }

    [Fact]
    public async Task CheckBlock_WithNullLocation_ReturnsOkWithMessage()
    {
        // Arrange
        var ipAddress = "8.8.8.8";

        _clientIPServiceMock.Setup(x => x.GetClientIP())
            .Returns(ipAddress);
        _clientIPServiceMock.Setup(x => x.IsValidIP(ipAddress))
            .Returns(true);
        _geoLocationServiceMock.Setup(x => x.GetLocationByIpAsync(ipAddress))
            .ReturnsAsync((GeoLocationResponse?)null);

        // Act
        var result = await _controller.CheckBlock();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().Be("Could not determine country from IP address");
    }

    [Fact]
    public async Task CheckBlock_WithException_LogsErrorAndReturnsInternalServerError()
    {
        // Arrange
        var ipAddress = "8.8.8.8";
        var userAgent = "TestAgent";

        _clientIPServiceMock.Setup(x => x.GetClientIP())
            .Returns(ipAddress);
        _clientIPServiceMock.Setup(x => x.IsValidIP(ipAddress))
            .Returns(true);
        _clientIPServiceMock.Setup(x => x.GetUserAgent())
            .Returns(userAgent);
        _geoLocationServiceMock.Setup(x => x.GetLocationByIpAsync(ipAddress))
            .ThrowsAsync(new Exception("API Error"));

        // Act
        var result = await _controller.CheckBlock();

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
        _logRepositoryMock.Verify(x => x.AddLog(It.Is<BlockedAttemptLog>(
            log => log.CountryCode == "ERROR")), Times.Once);
    }

    [Fact]
    public async Task GetLogs_WithPagination_ReturnsLogs()
    {
        // Arrange
        var pagination = new Pagination { PageNumber = 1, PageSize = 10 };
        var expectedLogs = new PaginatedResponse<BlockedAttemptLog>(
            new List<BlockedAttemptLog>(),
            0);

        _logRepositoryMock.Setup(x => x.GetAllLogs(pagination))
            .Returns(expectedLogs);

        // Act
        var result = await _controller.GetLogs(pagination);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(expectedLogs);
    }
}
