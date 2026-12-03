using CustomerService.API.Data;
using DotNetEnv;
using InvoicePro.Security.Extensions;
using InvoicePro.Security.Middleware;
using InvoicePro.Security.Options;
using Microsoft.EntityFrameworkCore;

var envPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "..", ".env"));
if (File.Exists(envPath)) Env.Load(envPath);

var builder = WebApplication.CreateBuilder(args);

var jwtOptions = new JwtOptions
{
    SecretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY")
        ?? builder.Configuration["Jwt:SecretKey"]
        ?? throw new InvalidOperationException("JWT_SECRET_KEY is not configured."),
    Issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? builder.Configuration["Jwt:Issuer"] ?? "InvoicePro.Auth",
    Audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? builder.Configuration["Jwt:Audience"] ?? "InvoicePro.Clients",
    ExpiryMinutes = 60
};

builder.Services.Configure<JwtOptions>(o =>
{
    o.SecretKey = jwtOptions.SecretKey;
    o.Issuer = jwtOptions.Issuer;
    o.Audience = jwtOptions.Audience;
    o.ExpiryMinutes = jwtOptions.ExpiryMinutes;
});

var conn = Environment.GetEnvironmentVariable("CONNECTION_STRING_CUSTOMER")
    ?? builder.Configuration.GetConnectionString("CustomerDb")
    ?? throw new InvalidOperationException("CONNECTION_STRING_CUSTOMER is not configured.");

builder.Services.AddDbContext<CustomerDbContext>(o => o.UseSqlServer(conn));
builder.Services.AddInvoiceProJwtAuth(jwtOptions);
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { service = "CustomerService", status = "Healthy" }));
app.Run();
