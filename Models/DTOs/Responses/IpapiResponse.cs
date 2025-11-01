namespace IpBlocker.Models.DTOs.Responses;

public class IpapiResponse
{
    public string? Ip { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public string? Country_Code { get; set; }
    public string? Country_Name { get; set; }
    public string? Org { get; set; }
}