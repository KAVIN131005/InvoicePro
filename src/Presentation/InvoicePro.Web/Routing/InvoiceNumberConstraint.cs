using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace InvoicePro.Web.Routing;

/// <summary>
/// Custom route constraint matching InvoicePro invoice numbers (e.g., INV-2026-0001).
/// </summary>
public sealed partial class InvoiceNumberConstraint : IRouteConstraint
{
    [GeneratedRegex(@"^[A-Z]{2,5}-\d{4}-\d{4}$", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex Pattern();

    public bool Match(
        HttpContext? httpContext,
        IRouter? route,
        string routeKey,
        RouteValueDictionary values,
        RouteDirection routeDirection)
    {
        if (!values.TryGetValue(routeKey, out var value) || value is null)
            return false;

        return Pattern().IsMatch(value.ToString() ?? string.Empty);
    }
}
