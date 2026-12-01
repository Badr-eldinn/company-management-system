namespace CompanyManagement.Business.Models;

public class JwtOptions
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "CompanyManagement";
    public string Audience { get; set; } = "CompanyManagement.Clients";
    public int ExpiryMinutes { get; set; } = 60;
}
