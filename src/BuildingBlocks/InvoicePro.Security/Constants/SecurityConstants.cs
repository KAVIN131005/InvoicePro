namespace InvoicePro.Security.Constants;

public static class SecurityConstants
{
    public const string PolicyBusinessOwnerOnly = "RequireBusinessOwner";
    public const string PolicyStaffOnly = "RequireStaff";
    public const string PolicyAuthenticatedUser = "RequireAuthenticated";

    public const string HeaderXContentTypeOptions = "X-Content-Type-Options";
    public const string HeaderXContentTypeOptionsValue = "nosniff";
    public const string HeaderXFrameOptions = "X-Frame-Options";
    public const string HeaderXFrameOptionsValue = "DENY";
    public const string HeaderReferrerPolicy = "Referrer-Policy";
    public const string HeaderReferrerPolicyValue = "strict-origin-when-cross-origin";
    public const string HeaderXXssProtection = "X-XSS-Protection";
    public const string HeaderXXssProtectionValue = "1; mode=block";
}
