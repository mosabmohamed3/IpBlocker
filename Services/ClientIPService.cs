using System.Net;
using System.Net.Sockets;
using IpBlocker.Interfaces;
using IpBlocker.Models.DTOs.Settings;
using Microsoft.Extensions.Options;

namespace IpBlocker.Services;

public class ClientIPService(
    IHttpContextAccessor httpContextAccessor,
    IOptions<LocalTestIPSettings> testSettings) : IClientIPService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IOptions<LocalTestIPSettings> _testSettings = testSettings;

    public bool IsValidIP(string ip)
        => IPAddress.TryParse(ip, out var address) && IsPrivateOrLocal(address);

    public string GetUserAgent()
        => _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault() ?? "Unknown";

    public string? GetClientIP()
    {
        if (_testSettings.Value.Enabled && !string.IsNullOrEmpty(_testSettings.Value.IP))
            return _testSettings.Value.IP;

        var context = _httpContextAccessor.HttpContext;
        if (context == null) return null;

        var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
            return forwardedFor.Split(',')[0].Trim();

        var realIP = context.Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(realIP))
            return realIP;

        return context.Connection.RemoteIpAddress?.ToString();
    }

    private bool IsPrivateOrLocal(IPAddress address)
    {
        if (IPAddress.IsLoopback(address))
            return false;

        if (address.AddressFamily == AddressFamily.InterNetwork)
        {
            byte[] bytes = address.GetAddressBytes();
            switch (bytes[0])
            {
                case 10: // 10.0.0.0 – 10.255.255.255
                case 127: // 127.0.0.0 – 127.255.255.255
                    return false;
                case 172: // 172.16.0.0 – 172.31.255.255
                    if (bytes[1] >= 16 && bytes[1] <= 31)
                        return false;
                    break;
                case 192: // 192.168.0.0 – 192.168.255.255
                    if (bytes[1] == 168)
                        return false;
                    break;
            }
        }

        if (address.AddressFamily == AddressFamily.InterNetworkV6)
            if (address.IsIPv6LinkLocal || address.IsIPv6SiteLocal || address.Equals(IPAddress.IPv6Loopback))
                return false;

        return true;
    }
}

