using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using InvoicePro.Web.Constants;

namespace InvoicePro.Web.Validation;

/// <summary>
/// Custom ValidationAttribute enforcing the 15-character Indian GSTIN pattern.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed partial class GstinAttribute : ValidationAttribute
{
    [GeneratedRegex(@"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$", RegexOptions.Compiled)]
    private static partial Regex GstinRegex();

    public GstinAttribute() : base(ValidationMessages.InvalidGstin) { }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null || string.IsNullOrWhiteSpace(value.ToString()))
            return ValidationResult.Success;

        var gstin = value.ToString()!.Trim().ToUpperInvariant();
        return GstinRegex().IsMatch(gstin)
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessage ?? ValidationMessages.InvalidGstin);
    }
}
