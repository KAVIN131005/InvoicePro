using DotNetEnv;
using InvoicePro.Common.Constants;
using InvoicePro.Infrastructure;
using InvoicePro.Infrastructure.Seed;
using InvoicePro.Security.Middleware;
using InvoicePro.Security.Options;
using InvoicePro.Web.Filters;
using InvoicePro.Web.Middleware;
using InvoicePro.Web.Routing;

var envPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", ".env"));
if (File.Exists(envPath))
{
    Env.Load(envPath);
}

var builder = WebApplication.CreateBuilder(args);

var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING_MONOLITH")
    ?? builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Database connection string is not configured.");

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services.Configure<ApiKeysOptions>(opts =>
{
    opts.InternalServiceApiKey = Environment.GetEnvironmentVariable("INTERNAL_SERVICE_API_KEY") ?? string.Empty;
    opts.OnlinePaymentApiKey = Environment.GetEnvironmentVariable("ONLINE_PAYMENT_API_KEY") ?? string.Empty;
    opts.FoundryApiKey = Environment.GetEnvironmentVariable("FOUNDRY_API_KEY") ?? string.Empty;
});

builder.Services.AddMonolithInfrastructure(connectionString);

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddRouting(options =>
{
    options.ConstraintMap.Add("invoiceNo", typeof(InvoiceNumberConstraint));
});

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<AuditActionFilter>();
});

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("RequireStaff", policy => policy.RequireRole(RoleNames.BusinessOwner, RoleNames.Accountant));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

if (app.Environment.IsDevelopment() || args.Contains("--seed"))
{
    await DbSeeder.SeedAsync(app.Services);
}
if (args.Contains("--seed"))
{
    return;
}

app.Run();
