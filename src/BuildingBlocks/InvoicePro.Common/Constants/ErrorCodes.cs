namespace InvoicePro.Common.Constants;

/// <summary>
/// Centralized error codes and user-safe error messages.
/// </summary>
public static class ErrorCodes
{
    public const string NotFound = "ERR_NOT_FOUND";
    public const string BusinessRuleViolation = "ERR_BUSINESS_RULE";
    public const string DuplicateResource = "ERR_DUPLICATE";
    public const string ValidationFailed = "ERR_VALIDATION";
    public const string Unauthorized = "ERR_UNAUTHORIZED";
    public const string Unexpected = "ERR_UNEXPECTED";

    public const string CustomerNotFoundMessage = "The requested customer could not be found.";
    public const string ProductNotFoundMessage = "The requested product could not be found.";
    public const string TaxRateNotFoundMessage = "The requested tax rate could not be found.";
    public const string InvoiceNotFoundMessage = "The requested invoice could not be found.";
    public const string PaymentExceedsBalanceMessage = "Payment amount cannot exceed the outstanding invoice balance.";
    public const string PaymentMustBePositiveMessage = "Payment amount must be greater than zero.";
    public const string DuplicatePaymentMessage = "A payment with this idempotency key has already been recorded.";
    public const string InvoiceAlreadyPaidMessage = "Cannot record payment for an invoice that is already fully paid or cancelled.";
    public const string InvoiceMustHaveLinesMessage = "An invoice must contain at least one line item.";
    public const string DuplicateEmailMessage = "A customer with this email address already exists.";
    public const string DuplicateSkuMessage = "A product with this SKU already exists.";
}
