using System.Diagnostics;
using InvoicePro.Common.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;

namespace InvoicePro.Web.Filters;

/// <summary>
/// Custom Action Filter for structured request timing and session state tracking.
/// </summary>
public sealed class AuditActionFilter(ILogger<AuditActionFilter> logger) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var sw = Stopwatch.StartNew();
        var path = context.HttpContext.Request.Path.Value ?? "/";
        var user = context.HttpContext.User.Identity?.Name ?? "Anonymous";

        if (context.HttpContext.User.Identity?.IsAuthenticated == true)
        {
            context.HttpContext.Session.SetString(AppConstants.SessionUserRoleKey,
                context.HttpContext.User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value ?? string.Empty);
        }

        var executedContext = await next();
        sw.Stop();

        if (executedContext.Exception is not null)
        {
            logger.LogError(executedContext.Exception,
                "Action {Action} failed for {User} at {Path} in {ElapsedMs}ms",
                context.ActionDescriptor.DisplayName, user, path, sw.ElapsedMilliseconds);
        }
        else
        {
            logger.LogInformation(
                "Action {Action} completed for {User} at {Path} in {ElapsedMs}ms",
                context.ActionDescriptor.DisplayName, user, path, sw.ElapsedMilliseconds);
        }
    }
}
