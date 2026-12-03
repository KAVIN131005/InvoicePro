namespace InvoicePro.Security.Options;

/// <summary>
/// Centralized API keys bound from .env / User Secrets / Azure Key Vault.
/// Never hardcode API keys in controllers or services.
/// </summary>
public sealed class ApiKeysOptions
{
    public const string SectionName = "ApiKeys";
    public string InternalServiceApiKey { get; set; } = string.Empty;
    public string OnlinePaymentApiKey { get; set; } = string.Empty;
    public string FoundryApiKey { get; set; } = string.Empty;
}
