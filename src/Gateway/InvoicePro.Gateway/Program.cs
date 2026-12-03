using DotNetEnv;
using InvoicePro.Security.Extensions;
using InvoicePro.Security.Middleware;
using InvoicePro.Security.Options;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var envPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", ".env"));
if (File.Exists(envPath)) Env.Load(envPath);

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

var jwtOptions = new JwtOptions
{
    SecretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY")
        ?? builder.Configuration["Jwt:SecretKey"]
        ?? throw new InvalidOperationException("JWT_SECRET_KEY is not configured."),
    Issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? builder.Configuration["Jwt:Issuer"] ?? "InvoicePro.Auth",
    Audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? builder.Configuration["Jwt:Audience"] ?? "InvoicePro.Clients",
    ExpiryMinutes = 60
};

builder.Services.AddInvoiceProJwtAuth(jwtOptions);
builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
await app.UseOcelot();
app.Run();
