namespace IpBlocker.Models.DTOs.Settings;

public class GeoLocationAPISettings
{
    public required string BaseUrl { get; set; }
    public int RateLimitDurationMinutes { get; set; }
}