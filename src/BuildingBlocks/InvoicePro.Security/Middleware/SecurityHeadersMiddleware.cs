using InvoicePro.Security.Constants;
using Microsoft.AspNetCore.Http;

namespace InvoicePro.Security.Middleware;

/// <summary>
/// Appends defensive security headers to every HTTP response.
/// </summary>
public sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers.TryAdd(SecurityConstants.HeaderXContentTypeOptions, SecurityConstants.HeaderXContentTypeOptionsValue);
        context.Response.Headers.TryAdd(SecurityConstants.HeaderXFrameOptions, SecurityConstants.HeaderXFrameOptionsValue);
        context.Response.Headers.TryAdd(SecurityConstants.HeaderReferrerPolicy, SecurityConstants.HeaderReferrerPolicyValue);
        context.Response.Headers.TryAdd(SecurityConstants.HeaderXXssProtection, SecurityConstants.HeaderXXssProtectionValue);

        await next(context);
    }
}
