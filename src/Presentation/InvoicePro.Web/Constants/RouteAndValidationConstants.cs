namespace InvoicePro.Web.Constants;

public static class RouteNames
{
    public const string Home = "Home";
    public const string Customers = "Customers";
    public const string Products = "Products";
    public const string TaxRates = "TaxRates";
    public const string Invoices = "Invoices";
    public const string Payments = "Payments";
    public const string Reports = "Reports";
    public const string Settings = "Settings";
    public const string Portal = "Portal";
    public const string Account = "Account";
}

public static class ValidationMessages
{
    public const string InvalidGstin = "GSTIN must be a valid 15-character alphanumeric Indian GSTIN (e.g., 29ABCDE1234F1Z5).";
    public const string DueDateBeforeIssueDate = "Due date cannot be earlier than the invoice issue date.";
    public const string EmailAlreadyInUse = "This email address is already registered to another customer.";
    public const string AtLeastOneLineRequired = "Please add at least one product line item.";
    public const string PasswordsDoNotMatch = "Password and confirmation password do not match.";
}
