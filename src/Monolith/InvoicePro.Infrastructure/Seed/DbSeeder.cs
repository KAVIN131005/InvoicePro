using InvoicePro.Common.Constants;
using InvoicePro.Domain.Entities;
using InvoicePro.Infrastructure.Identity;
using InvoicePro.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InvoicePro.Infrastructure.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await context.Database.MigrateAsync();

        string[] roles = [RoleNames.BusinessOwner, RoleNames.Accountant, RoleNames.Customer];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        if (!await context.BusinessProfiles.AnyAsync())
        {
            context.BusinessProfiles.Add(new BusinessProfile
            {
                BusinessName = "InvoicePro Demo Solutions Pvt Ltd",
                Gstin = "29ABCDE1234F1Z5",
                StateCode = "29",
                Address = "100 MG Road, Bengaluru, Karnataka",
                Email = "billing@invoicepro.local",
                Phone = "+91-80-40001000",
                InvoicePrefix = "INV"
            });
        }

        if (!await context.TaxRates.AnyAsync())
        {
            context.TaxRates.AddRange(
                new TaxRate { Name = "GST 0%", RatePercentage = 0m, IsActive = true },
                new TaxRate { Name = "GST 5%", RatePercentage = 5m, IsActive = true },
                new TaxRate { Name = "GST 12%", RatePercentage = 12m, IsActive = true },
                new TaxRate { Name = "GST 18%", RatePercentage = 18m, IsActive = true },
                new TaxRate { Name = "GST 28%", RatePercentage = 28m, IsActive = true }
            );
        }

        await context.SaveChangesAsync();

        await EnsureUserAsync(userManager, "owner@invoicepro.local", "Owner@123!", "Aarav Mehta (Owner)", RoleNames.BusinessOwner);
        await EnsureUserAsync(userManager, "accountant@invoicepro.local", "Accountant@123!", "Priya Sharma (Accountant)", RoleNames.Accountant);
        var customerUser = await EnsureUserAsync(userManager, "customer@invoicepro.local", "Customer@123!", "Rohan Verma (Customer)", RoleNames.Customer);

        if (!await context.Customers.AnyAsync() && customerUser is not null)
        {
            var cust1 = new Customer
            {
                Name = "Rohan Verma Enterprises",
                Email = "customer@invoicepro.local",
                Phone = "+91-9876543210",
                Gstin = "29ABCDE5678G1Z2",
                StateCode = "29",
                BillingAddress = "42 Indiranagar, Bengaluru",
                CreditLimit = 500000m,
                ApplicationUserId = customerUser.Id
            };
            var cust2 = new Customer
            {
                Name = "TechNova Mumbai Pvt Ltd",
                Email = "accounts@technova.in",
                Phone = "+91-9820012345",
                Gstin = "27AABCT1234H1Z8",
                StateCode = "27",
                BillingAddress = "BKC, Mumbai, Maharashtra",
                CreditLimit = 1000000m
            };
            context.Customers.AddRange(cust1, cust2);
            await context.SaveChangesAsync();
        }

        if (!await context.Products.AnyAsync())
        {
            var gst18 = await context.TaxRates.FirstOrDefaultAsync(t => t.RatePercentage == 18m);
            var prod1 = new Product { Sku = "SVC-CLOUD", Name = "Cloud Architecture Retainer", HsnSacCode = "998314", UnitPrice = 25000m, IsActive = true };
            var prod2 = new Product { Sku = "LIC-PRO", Name = "InvoicePro Annual License", HsnSacCode = "997331", UnitPrice = 12000m, IsActive = true };
            if (gst18 is not null)
            {
                prod1.ProductTaxRates.Add(new ProductTaxRate { TaxRateId = gst18.Id });
                prod2.ProductTaxRates.Add(new ProductTaxRate { TaxRateId = gst18.Id });
            }
            context.Products.AddRange(prod1, prod2);
            await context.SaveChangesAsync();
        }
    }

    private static async Task<ApplicationUser?> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string fullName,
        string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is not null) return user;

        user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, role);

        return user;
    }
}
