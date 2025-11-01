using IpBlocker.Helper;

namespace IpBlocker.Models.DTOs.Requests;

public class GetAllBlockedCountriesFilter : Pagination
{
    public string? Filter { get; set; }
}
