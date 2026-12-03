namespace InvoicePro.Common.Constants;

/// <summary>
/// Shared application-wide constants for formatting, pagination, and tax defaults.
/// </summary>
public static class AppConstants
{
    public const string DefaultCurrencyCode = "INR";
    public const string DefaultCurrencySymbol = "₹";
    public const int DefaultPageNumber = 1;
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;
    public const int MoneyDecimalPlaces = 2;
    public const int TaxRateDecimalPlaces = 2;
    public const int DefaultPaymentTermDays = 30;
    public const string CorrelationIdHeader = "X-Correlation-Id";
    public const string IdempotencyKeyHeader = "X-Idempotency-Key";
    public const string ApiKeyHeader = "X-Api-Key";
    public const string SessionBusinessIdKey = "ActiveBusinessId";
    public const string SessionUserRoleKey = "ActiveUserRole";
}
