namespace InvoicePro.Common.Helpers;

/// <summary>
/// Result of GST breakdown calculation for a single invoice line.
/// </summary>
public sealed record GstCalculationResult(
    decimal TaxableAmount,
    decimal CgstRate,
    decimal CgstAmount,
    decimal SgstRate,
    decimal SgstAmount,
    decimal IgstRate,
    decimal IgstAmount,
    decimal TotalTax,
    decimal LineTotal);

/// <summary>
/// Shared GST tax engine supporting intra-state (CGST + SGST) and inter-state (IGST).
/// </summary>
public static class GstCalculator
{
    public static GstCalculationResult CalculateLineTax(
        decimal unitPrice,
        decimal quantity,
        decimal totalGstRate,
        string businessStateCode,
        string customerStateCode)
    {
        var taxableAmount = MoneyHelper.Round(unitPrice * quantity);
        var isIntraState = string.Equals(
            businessStateCode?.Trim(),
            customerStateCode?.Trim(),
            StringComparison.OrdinalIgnoreCase);

        if (isIntraState)
        {
            var halfRate = Math.Round(totalGstRate / 2m, 2, MidpointRounding.AwayFromZero);
            var cgstAmount = MoneyHelper.CalculatePercentage(taxableAmount, halfRate);
            var sgstAmount = MoneyHelper.CalculatePercentage(taxableAmount, halfRate);
            var totalTax = MoneyHelper.Round(cgstAmount + sgstAmount);
            return new GstCalculationResult(
                taxableAmount,
                halfRate,
                cgstAmount,
                halfRate,
                sgstAmount,
                0m,
                0m,
                totalTax,
                MoneyHelper.Round(taxableAmount + totalTax));
        }

        var igstAmount = MoneyHelper.CalculatePercentage(taxableAmount, totalGstRate);
        return new GstCalculationResult(
            taxableAmount,
            0m,
            0m,
            0m,
            0m,
            totalGstRate,
            igstAmount,
            igstAmount,
            MoneyHelper.Round(taxableAmount + igstAmount));
    }
}
