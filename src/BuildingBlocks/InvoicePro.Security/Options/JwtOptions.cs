namespace InvoicePro.Security.Options;

/// <summary>
/// Centralized JWT configuration bound from environment variables or Azure Key Vault.
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 60;
}
