namespace InvoicePro.Common.Constants;

/// <summary>
/// Centralized application role names used across Identity, JWT, and Ocelot policies.
/// </summary>
public static class RoleNames
{
    public const string BusinessOwner = "BusinessOwner";
    public const string Accountant = "Accountant";
    public const string Customer = "Customer";

    public const string StaffRoles = $"{BusinessOwner},{Accountant}";
    public const string AllRoles = $"{BusinessOwner},{Accountant},{Customer}";
}
