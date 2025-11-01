using System.Collections.Concurrent;
using System.Text.Json;
using IpBlocker.Interfaces;
using IpBlocker.Models.DTOs.Responses;
using IpBlocker.Models.DTOs.Settings;
using Microsoft.Extensions.Options;

namespace IpBlocker.Services;

public class GeoLocationService(
    HttpClient httpClient,
    IOptions<GeoLocationAPISettings> settings,
    IServiceScopeFactory serviceScopeFactory,
    ILogger<GeoLocationService> logger) : IGeoLocationService
{
    private readonly HttpClient _httpClient = httpClient;
        private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;

    private readonly ILogger<GeoLocationService> _logger = logger;
    private readonly GeoLocationAPISettings _settings = settings.Value;
    private readonly ConcurrentDictionary<string, DateTime> _ipRateLimits = new();

    public async Task<GeoLocationResponse?> GetLocationByIpAsync(string ipAddress)
    {
        if (_ipRateLimits.TryGetValue(ipAddress, out var limitUntil) && 
            DateTime.UtcNow < limitUntil)
        {
            return null;
        }

        try
        {
            var url = string.Format(_settings.BaseUrl, ipAddress);
            var request = new HttpRequestMessage(HttpMethod.Get, url);

            using var scope = _serviceScopeFactory.CreateScope();
            var clientIPService = scope.ServiceProvider.GetRequiredService<IClientIPService>();

            request.Headers.Add("User-Agent", clientIPService.GetUserAgent());
            var response = await _httpClient.SendAsync(request);

            if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                _ipRateLimits[ipAddress] = DateTime.UtcNow.AddMinutes(_settings.RateLimitDurationMinutes);
                _logger.LogWarning("Rate limit hit for IP: {IpAddress}. Waiting 1 minute.", ipAddress);
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("API returned {StatusCode} for IP: {IpAddress}", response.StatusCode, ipAddress);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<IpapiResponse>(
                content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (data == null || string.IsNullOrEmpty(data.Country_Code))
            {
                _logger.LogWarning("Invalid response data for IP: {IpAddress}", ipAddress);
                return null;
            }

            _ipRateLimits.TryRemove(ipAddress, out _);

            return new GeoLocationResponse
            {
                Ip = data.Ip ?? ipAddress,
                CountryCode = data.Country_Code,
                CountryName = data.Country_Name ?? string.Empty,
                City = data.City ?? string.Empty,
                Region = data.Region ?? string.Empty,
                Org = data.Org ?? string.Empty
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error for IP: {IpAddress}", ipAddress);
            return null;
        }
    }
}