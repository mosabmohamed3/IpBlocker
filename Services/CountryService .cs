using IpBlocker.Interfaces;

namespace IpBlocker.Services;

public class CountryService : ICountryService
{
    private readonly Dictionary<string, string> _countryNames = new(StringComparer.OrdinalIgnoreCase)
    {
        { "US", "United States" },
        { "GB", "United Kingdom" },
        { "EG", "Egypt" },
        { "CA", "Canada" },
        { "FR", "France" },
        { "DE", "Germany" },
        { "IT", "Italy" },
        { "ES", "Spain" },
        { "CN", "China" },
        { "JP", "Japan" },
        { "IN", "India" },
        { "BR", "Brazil" },
        { "AU", "Australia" },
        { "RU", "Russia" },
        { "MX", "Mexico" },
        { "NL", "Netherlands" },
        { "SE", "Sweden" },
        { "NO", "Norway" },
        { "DK", "Denmark" },
        { "FI", "Finland" },
        { "PL", "Poland" },
        { "BE", "Belgium" },
        { "CH", "Switzerland" },
        { "AT", "Austria" },
        { "PT", "Portugal" },
        { "GR", "Greece" },
        { "CZ", "Czech Republic" },
        { "HU", "Hungary" },
        { "RO", "Romania" },
        { "BG", "Bulgaria" },
        { "IE", "Ireland" },
        { "NZ", "New Zealand" },
        { "SG", "Singapore" },
        { "HK", "Hong Kong" },
        { "KR", "South Korea" },
        { "TH", "Thailand" },
        { "MY", "Malaysia" },
        { "ID", "Indonesia" },
        { "PH", "Philippines" },
        { "VN", "Vietnam" },
        { "ZA", "South Africa" },
        { "NG", "Nigeria" },
        { "KE", "Kenya" },
        { "AR", "Argentina" },
        { "CL", "Chile" },
        { "CO", "Colombia" },
        { "PE", "Peru" },
        { "VE", "Venezuela" },
        { "SA", "Saudi Arabia" },
        { "AE", "United Arab Emirates" },
        { "TR", "Turkey" },
        { "PK", "Pakistan" },
        { "BD", "Bangladesh" },
        { "UA", "Ukraine" }
    };

    public string GetCountryName(string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode))
            return "Unknown";

        return _countryNames.TryGetValue(countryCode.ToUpper(), out var name)
            ? name
            : countryCode;
    }
}
