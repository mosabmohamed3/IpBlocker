namespace IpBlocker.Models.DTOs.Responses;

public class GeoLocationResponse
{
    public string Ip { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string Org { get; set; } = string.Empty;
}
