using IpBlocker.Helper;
using IpBlocker.Interfaces;
using IpBlocker.Models;
using IpBlocker.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace IpBlocker.Controllers;

[ApiController]
[Route("api/ip")]
public class IpController(
    IGeoLocationService geoLocationService,
    IClientIPService clientIPService,
    ICountryRepository countryRepository,
    ILogRepository logRepository) : ControllerBase
{
    private readonly ICountryRepository _countryRepository = countryRepository;
    private readonly ILogRepository _logRepository = logRepository;
    private readonly IGeoLocationService _geoLocationService = geoLocationService;
    private readonly IClientIPService _clientIPService = clientIPService;

    [HttpGet("lookup")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> LookupIp([FromQuery] string? ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            ipAddress = _clientIPService.GetClientIP();

        if (ipAddress == null)
            return BadRequest(new { message = "IP address is required" });

        if (!_clientIPService.IsValidIP(ipAddress))
            return BadRequest(new { message = $"Invalid IP address format: {ipAddress}" });

        try
        {
            var location = await _geoLocationService.GetLocationByIpAsync(ipAddress!);

            if (location == null)
                return NotFound(new { message = $"Could not find location information for IP: {ipAddress}" });

            return Ok(location);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while looking up the IP address", error = ex.Message });
        }
    }

    [HttpGet("check-block")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CheckBlock()
    {
        var ipAddress = _clientIPService.GetClientIP();

        if (ipAddress == null)
            return BadRequest(new { message = "IP address is required" });

        if (!_clientIPService.IsValidIP(ipAddress))
            return BadRequest(new { message = $"Invalid IP address format: {ipAddress}" });

        var userAgent = _clientIPService.GetUserAgent();

        try
        {
            var location = await _geoLocationService.GetLocationByIpAsync(ipAddress);
            if (location == null)
                return Ok("Could not determine country from IP address");

            var isBlocked = _countryRepository.IsCountryBlocked(location.CountryCode);

            var log = new BlockedAttemptLog
            {
                IpAddress = ipAddress,
                Timestamp = DateTime.UtcNow,
                CountryCode = location.CountryCode,
                IsBlocked = isBlocked,
                UserAgent = userAgent
            };
            _logRepository.AddLog(log);

            var Message = isBlocked
                    ? $"Access denied: Your country ({location.CountryName}) is currently blocked"
                    : "Access allowed";

            return Ok(Message);
        }
        catch (Exception ex)
        {
            var log = new BlockedAttemptLog
            {
                IpAddress = ipAddress,
                Timestamp = DateTime.UtcNow,
                CountryCode = "ERROR",
                IsBlocked = false,
                UserAgent = userAgent
            };
            _logRepository.AddLog(log);

            return StatusCode(500, new { message = "An error occurred while checking block status", error = ex.Message });
        }
    }

    [HttpGet("logs")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLogs([FromQuery] Pagination pagination)
        => Ok(_logRepository.GetAllLogs(pagination));
}