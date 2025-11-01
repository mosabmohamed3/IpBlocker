
using IpBlocker.Interfaces;
using IpBlocker.Models.DTOs;
using IpBlocker.Models.DTOs.Requests;
using IpBlocker.Models.Entities;
using IpBlocker.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace IpBlocker.Controllers;

[ApiController]
[Route("api/countries")]
public class CountriesController(
    ICountryRepository countryRepository,
    ICountryService countryService) : ControllerBase
{
    private readonly ICountryRepository _countryRepository = countryRepository;
    private readonly ICountryService _countryService = countryService;

    [HttpPost("block")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult BlockCountry([FromBody] BlockCountryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CountryCode) || request.CountryCode.Length != 2)
            return BadRequest(new { message = "Country code must be a 2-letter ISO code (e.g., US, GB, EG)" });

        var countryCode = request.CountryCode.ToUpper();

        if (_countryRepository.IsCountryBlocked(countryCode))
            return Conflict(new { message = $"Country {countryCode} is already blocked" });

        var countryName = _countryService.GetCountryName(countryCode);

        var blockedCountry = new BlockedCountry
        {
            CountryCode = countryCode,
            CountryName = countryName,
            BlockedAt = DateTime.UtcNow,
            IsTemporary = false
        };

        if (_countryRepository.AddBlockedCountry(blockedCountry))
            return StatusCode(201);

        return StatusCode(500, new { message = "Failed to add country to blocked list" });
    }

    [HttpDelete("block/{countryCode}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult UnblockCountry(string countryCode)
    {
        if (string.IsNullOrWhiteSpace(countryCode))
            return BadRequest(new { message = "Country code is required" });

        if (!_countryRepository.IsCountryBlocked(countryCode))
            return NotFound(new { message = $"Country {countryCode.ToUpper()} is not in the blocked list" });

        if (_countryRepository.RemoveBlockedCountry(countryCode))
            return Ok(new { message = $"Country {countryCode.ToUpper()} has been unblocked" });


        return StatusCode(500, new { message = "Failed to remove country from blocked list" });
    }

    [HttpGet("blocked")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetBlockedCountries(
        [FromQuery] string? filter = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var filterObj = new GetAllBlockedCountriesFilter
        {
            Filter = filter,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        return Ok(_countryRepository.GetAllBlockedCountries(filterObj));
    }

    [HttpPost("temporal-block")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult TemporalBlockCountry([FromBody] TemporalBlockRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CountryCode) || request.CountryCode.Length != 2)
            return BadRequest(new { message = "Country code must be a 2-letter ISO code (e.g., US, GB, EG)" });

        if (request.DurationMinutes < 1 || request.DurationMinutes > 1440)
            return BadRequest(new { message = "Duration must be between 1 and 1440 minutes (24 hours)" });

        var countryCode = request.CountryCode.ToUpper();

        var existingBlock = _countryRepository.GetBlockedCountry(countryCode);
        if (existingBlock != null)
        {
            if (existingBlock.IsTemporary)
                return Conflict(new
                {
                    message = $"Country {countryCode} is already temporarily blocked until {existingBlock.ExpiresAt:yyyy-MM-dd HH:mm:ss} UTC"
                });
            else
                return Conflict(new
                {
                    message = $"Country {countryCode} is permanently blocked. Remove the permanent block first."
                });
        }

        var countryName = _countryService.GetCountryName(countryCode);
        var expiresAt = DateTime.UtcNow.AddMinutes(request.DurationMinutes);

        var blockedCountry = new BlockedCountry
        {
            CountryCode = countryCode,
            CountryName = countryName,
            BlockedAt = DateTime.UtcNow,
            IsTemporary = true,
            ExpiresAt = expiresAt
        };

        if (_countryRepository.AddBlockedCountry(blockedCountry))
            return StatusCode(201);

        return StatusCode(500, new { message = "Failed to add temporal block" });
    }
}