namespace IpBlocker.Models.Entities;

public class BlockedCountry
{
    public required string CountryCode { get; init; }
    public required string CountryName { get; set; }
    public DateTime BlockedAt { get; set; }
    public bool IsTemporary { get; set; }
    public DateTime? ExpiresAt { get; set; }
}
