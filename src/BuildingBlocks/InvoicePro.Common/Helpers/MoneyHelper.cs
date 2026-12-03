using InvoicePro.Common.Constants;

namespace InvoicePro.Common.Helpers;

/// <summary>
/// Centralized monetary rounding and percentage calculation helpers using decimal.
/// </summary>
public static class MoneyHelper
{
    public static decimal Round(decimal value) =>
        Math.Round(value, AppConstants.MoneyDecimalPlaces, MidpointRounding.AwayFromZero);

    public static decimal CalculatePercentage(decimal amount, decimal percentage) =>
        Round(amount * (percentage / 100m));
}
