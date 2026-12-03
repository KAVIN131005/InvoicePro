using Azure.Identity;
using Microsoft.Extensions.Configuration;

namespace InvoicePro.Security.Extensions;

public static class FeatureFlags
{
    public const string EnableOnlinePaymentLinks = "EnableOnlinePaymentLinks";
}

/// <summary>
/// Centralizes Azure Key Vault & Azure App Configuration wiring with Managed Identity / OIDC.
/// Gracefully skips when endpoints are not configured (for zero-cost local development).
/// </summary>
public static class AzureConfigExtensions
{
    public static IConfigurationBuilder AddInvoiceProCloudConfig(this IConfigurationBuilder config)
    {
        var keyVaultUri = Environment.GetEnvironmentVariable("AZURE_KEYVAULT_URI");
        if (!string.IsNullOrWhiteSpace(keyVaultUri) && Uri.TryCreate(keyVaultUri, UriKind.Absolute, out var kvUri))
        {
            config.AddAzureKeyVault(kvUri, new DefaultAzureCredential());
        }

        var appConfigEndpoint = Environment.GetEnvironmentVariable("AZURE_APPCONFIG_ENDPOINT");
        if (!string.IsNullOrWhiteSpace(appConfigEndpoint) && Uri.TryCreate(appConfigEndpoint, UriKind.Absolute, out var acUri))
        {
            config.AddAzureAppConfiguration(options =>
            {
                options.Connect(acUri, new DefaultAzureCredential())
                    .UseFeatureFlags();
            });
        }

        return config;
    }
}
