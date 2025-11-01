using IpBlocker.Helper;
using IpBlocker.Models.DTOs.Requests;
using IpBlocker.Models.DTOs.Responses;
using IpBlocker.Models.Entities;

namespace IpBlocker.Repositories;

public interface ICountryRepository
{
    bool AddBlockedCountry(BlockedCountry country);
    bool RemoveBlockedCountry(string countryCode);
    PaginatedResponse<BlockedCountryDto> GetAllBlockedCountries(GetAllBlockedCountriesFilter filter);
    BlockedCountry? GetBlockedCountry(string countryCode);
    bool IsCountryBlocked(string countryCode);
    List<BlockedCountry> GetExpiredTemporalBlocks();
    int RemoveExpiredTemporalBlocks();
}
