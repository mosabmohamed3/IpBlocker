using IpBlocker.Models.DTOs.Responses;

namespace IpBlocker.Interfaces;

public interface IGeoLocationService
{
    Task<GeoLocationResponse?> GetLocationByIpAsync(string ipAddress);
}
