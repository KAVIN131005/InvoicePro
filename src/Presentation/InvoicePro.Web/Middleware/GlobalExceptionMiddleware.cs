using System.Net;
using System.Text.Json;
using InvoicePro.Common.Constants;
using InvoicePro.Common.Exceptions;

namespace InvoicePro.Web.Middleware;

public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AppException ex)
        {
            logger.LogWarning(ex, "Handled domain/application exception: {ErrorCode}", ex.ErrorCode);
            await WriteErrorResponseAsync(context, ex.StatusCode, ex.ErrorCode, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception on {Path}", context.Request.Path);
            await WriteErrorResponseAsync(context, (int)HttpStatusCode.InternalServerError, ErrorCodes.Unexpected, "An unexpected error occurred.");
        }
    }

    private static async Task WriteErrorResponseAsync(HttpContext context, int statusCode, string code, string message)
    {
        var isApiOrAjax = context.Request.Headers["X-Requested-With"] == "XMLHttpRequest"
                          || context.Request.Path.StartsWithSegments("/api");

        if (isApiOrAjax)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { errorCode = code, message }));
            return;
        }

        context.Response.Redirect("/Home/Error");
    }
}
