using InvoicePro.Common.Constants;
using InvoicePro.Security.Extensions;
using InvoicePro.Security.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CustomerService.API.Controllers;

public sealed record TokenRequest(string Email, string Role);

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IOptions<JwtOptions> jwtOptions) : ControllerBase
{
    [HttpPost("token")]
    [AllowAnonymous]
    public IActionResult IssueToken([FromBody] TokenRequest request)
    {
        string[] allowedRoles = [RoleNames.BusinessOwner, RoleNames.Accountant, RoleNames.Customer];
        if (!allowedRoles.Contains(request.Role))
            return BadRequest(new { error = "Invalid role requested." });

        var token = JwtServiceExtensions.GenerateToken(jwtOptions.Value, Guid.NewGuid().ToString("N"), request.Email, request.Role);
        return Ok(new { accessToken = token, tokenType = "Bearer", expiresInMinutes = jwtOptions.Value.ExpiryMinutes });
    }
}
