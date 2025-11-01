using FluentAssertions;
using IpBlocker.Models.DTOs.Settings;
using IpBlocker.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Moq;
using System.Net;

namespace IpBlocker.Tests.Services;

public class ClientIPServiceTests
{
    private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
    private readonly Mock<IOptions<LocalTestIPSettings>> _testSettingsMock;
    private readonly ClientIPService _service;

    public ClientIPServiceTests()
    {
        _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        _testSettingsMock = new Mock<IOptions<LocalTestIPSettings>>();
        
        _testSettingsMock.Setup(x => x.Value)
            .Returns(new LocalTestIPSettings { Enabled = false, IP = string.Empty });

        _service = new ClientIPService(
            _httpContextAccessorMock.Object,
            _testSettingsMock.Object);
    }

    [Fact]
    public void IsValidIP_WithValidPublicIP_ReturnsTrue()
    {
        // Arrange
        var ipAddress = "8.8.8.8";

        // Act
        var result = _service.IsValidIP(ipAddress);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsValidIP_WithPrivateIP_ReturnsFalse()
    {
        // Arrange
        var ipAddress = "192.168.1.1";

        // Act
        var result = _service.IsValidIP(ipAddress);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValidIP_WithLoopback_ReturnsFalse()
    {
        // Arrange
        var ipAddress = "127.0.0.1";

        // Act
        var result = _service.IsValidIP(ipAddress);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValidIP_WithInvalidIP_ReturnsFalse()
    {
        // Arrange
        var ipAddress = "invalid-ip";

        // Act
        var result = _service.IsValidIP(ipAddress);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void GetUserAgent_WithHttpContext_ReturnsUserAgent()
    {
        // Arrange
        var userAgent = "Mozilla/5.0";
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["User-Agent"] = userAgent;
        
        _httpContextAccessorMock.Setup(x => x.HttpContext)
            .Returns(httpContext);

        // Act
        var result = _service.GetUserAgent();

        // Assert
        result.Should().Be(userAgent);
    }

    [Fact]
    public void GetUserAgent_WithoutHttpContext_ReturnsUnknown()
    {
        // Arrange
        _httpContextAccessorMock.Setup(x => x.HttpContext)
            .Returns((HttpContext?)null);

        // Act
        var result = _service.GetUserAgent();

        // Assert
        result.Should().Be("Unknown");
    }

    [Fact]
    public void GetClientIP_WithTestSettingsEnabled_ReturnsTestIP()
    {
        // Arrange
        var testIP = "123.45.67.89";
        _testSettingsMock.Setup(x => x.Value)
            .Returns(new LocalTestIPSettings { Enabled = true, IP = testIP });

        var service = new ClientIPService(
            _httpContextAccessorMock.Object,
            _testSettingsMock.Object);

        // Act
        var result = service.GetClientIP();

        // Assert
        result.Should().Be(testIP);
    }

    [Fact]
    public void GetClientIP_WithXForwardedFor_ReturnsFirstIP()
    {
        // Arrange
        var forwardedIP = "1.2.3.4, 5.6.7.8";
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-Forwarded-For"] = forwardedIP;

        _httpContextAccessorMock.Setup(x => x.HttpContext)
            .Returns(httpContext);

        _testSettingsMock.Setup(x => x.Value)
            .Returns(new LocalTestIPSettings { Enabled = false, IP = string.Empty });

        // Act
        var result = _service.GetClientIP();

        // Assert
        result.Should().Be("1.2.3.4");
    }

    [Fact]
    public void GetClientIP_WithXRealIP_ReturnsRealIP()
    {
        // Arrange
        var realIP = "9.9.9.9";
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-Real-IP"] = realIP;

        _httpContextAccessorMock.Setup(x => x.HttpContext)
            .Returns(httpContext);

        _testSettingsMock.Setup(x => x.Value)
            .Returns(new LocalTestIPSettings { Enabled = false, IP = string.Empty });

        // Act
        var result = _service.GetClientIP();

        // Assert
        result.Should().Be(realIP);
    }

    [Fact]
    public void GetClientIP_WithRemoteIPAddress_ReturnsRemoteIP()
    {
        // Arrange
        var remoteIP = IPAddress.Parse("8.8.4.4");
        var httpContext = new DefaultHttpContext();
        httpContext.Connection.RemoteIpAddress = remoteIP;

        _httpContextAccessorMock.Setup(x => x.HttpContext)
            .Returns(httpContext);

        _testSettingsMock.Setup(x => x.Value)
            .Returns(new LocalTestIPSettings { Enabled = false, IP = string.Empty });

        // Act
        var result = _service.GetClientIP();

        // Assert
        result.Should().Be(remoteIP.ToString());
    }

    [Fact]
    public void GetClientIP_WithoutHttpContext_ReturnsNull()
    {
        // Arrange
        _httpContextAccessorMock.Setup(x => x.HttpContext)
            .Returns((HttpContext?)null);

        _testSettingsMock.Setup(x => x.Value)
            .Returns(new LocalTestIPSettings { Enabled = false, IP = string.Empty });

        // Act
        var result = _service.GetClientIP();

        // Assert
        result.Should().BeNull();
    }
}
