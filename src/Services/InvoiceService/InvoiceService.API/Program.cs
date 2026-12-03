using DotNetEnv;
using InvoicePro.Messaging.Abstractions;
using InvoicePro.Messaging.Implementations;
using InvoicePro.Security.Extensions;
using InvoicePro.Security.Middleware;
using InvoicePro.Security.Options;
using InvoiceService.API.Data;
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

var conn = Environment.GetEnvironmentVariable("CONNECTION_STRING_INVOICE")
    ?? builder.Configuration.GetConnectionString("InvoiceDb")
    ?? throw new InvalidOperationException("CONNECTION_STRING_INVOICE is not configured.");

var redisConn = Environment.GetEnvironmentVariable("REDIS_CONNECTION") ?? "localhost:6379";

builder.Services.AddDbContext<InvoiceDbContext>(o => o.UseSqlServer(conn));
builder.Services.AddStackExchangeRedisCache(o => o.Configuration = redisConn);

builder.Services.Configure<MessagingOptions>(o =>
{
    o.Provider = Environment.GetEnvironmentVariable("MESSAGING_PROVIDER") ?? "Local";
    o.AzureServiceBusConnection = Environment.GetEnvironmentVariable("AZURE_SERVICEBUS_CONNECTION") ?? string.Empty;
});
builder.Services.AddSingleton<IEventBus, ServiceBusEventBus>();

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
app.MapGet("/health", () => Results.Ok(new { service = "InvoiceService", status = "Healthy" }));
app.Run();
