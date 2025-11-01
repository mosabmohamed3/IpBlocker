namespace IpBlocker.Interfaces;

public interface IClientIPService
{
    string? GetClientIP();
    string GetUserAgent();
    bool IsValidIP(string ip);
}