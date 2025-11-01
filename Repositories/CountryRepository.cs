using System.Collections.Concurrent;
using IpBlocker.Helper;
using IpBlocker.Models.DTOs.Requests;
using IpBlocker.Models.DTOs.Responses;
using IpBlocker.Models.Entities;

namespace IpBlocker.Repositories;

public class CountryRepository : ICountryRepository
{
    private readonly ConcurrentDictionary<string, BlockedCountry> _blockedCountries = new();

    public bool AddBlockedCountry(BlockedCountry country)
    {
        return _blockedCountries.TryAdd(country.CountryCode.ToUpper(), country);
    }

    public bool RemoveBlockedCountry(string countryCode)
    {
        return _blockedCountries.TryRemove(countryCode.ToUpper(), out _);
    }
    
    public PaginatedResponse<BlockedCountryDto> GetAllBlockedCountries(GetAllBlockedCountriesFilter filter)
    {
        var query = _blockedCountries.Values.AsEnumerable();

        var count = query.Count();

        if (!string.IsNullOrWhiteSpace(filter.Filter))
            query = _blockedCountries.Values
                    .Where(x =>
                            x.CountryCode.Contains(filter.Filter, StringComparison.OrdinalIgnoreCase) ||
                            x.CountryName.Contains(filter.Filter, StringComparison.OrdinalIgnoreCase));

        var data = query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(x => new BlockedCountryDto(
                x.CountryCode,
                x.CountryName
            ))
            .ToList();

        return new PaginatedResponse<BlockedCountryDto>(data, count);
    }

    public BlockedCountry? GetBlockedCountry(string countryCode)
    {
        _blockedCountries.TryGetValue(countryCode.ToUpper(), out var country);
        return country;
    }

    public bool IsCountryBlocked(string countryCode)
    {
        if (_blockedCountries.TryGetValue(countryCode.ToUpper(), out var country))
        {
            // Check if temporary block has expired
            if (country.IsTemporary && country.ExpiresAt.HasValue)
            {
                if (DateTime.UtcNow > country.ExpiresAt.Value)
                {
                    // Remove expired block
                    RemoveBlockedCountry(countryCode);
                    return false;
                }
            }
            return true;
        }
        return false;
    }


    public List<BlockedCountry> GetExpiredTemporalBlocks()
    {
        var now = DateTime.UtcNow;
        return _blockedCountries.Values
            .Where(c => c.IsTemporary && c.ExpiresAt.HasValue && c.ExpiresAt.Value <= now)
            .ToList();
    }

    public int RemoveExpiredTemporalBlocks()
    {
        var expired = GetExpiredTemporalBlocks();
        var count = 0;
        
        foreach (var country in expired)
            if (RemoveBlockedCountry(country.CountryCode))
                count++;
        
        return count;
    }
}