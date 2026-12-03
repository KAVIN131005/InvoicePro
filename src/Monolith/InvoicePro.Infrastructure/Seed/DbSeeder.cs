using InvoicePro.Common.Constants;
using InvoicePro.Common.Helpers;
using InvoicePro.Domain.Entities;
using InvoicePro.Domain.Enums;
using InvoicePro.Infrastructure.Identity;
using InvoicePro.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace InvoicePro.Infrastructure.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        await context.Database.MigrateAsync();

        string[] roles = [RoleNames.BusinessOwner, RoleNames.Accountant, RoleNames.Customer];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // 1. Business Profile (1)
        var business = await context.BusinessProfiles.FirstOrDefaultAsync();
        if (business is null)
        {
            business = new BusinessProfile
            {
                BusinessName = "InvoicePro Demo Solutions Pvt Ltd",
                Gstin = "29ABCDE1234F1Z5",
                StateCode = "29",
                Address = "100 MG Road, Bengaluru, Karnataka 560001",
                Email = "billing@invoicepro.demo",
                Phone = "+91-80-40001000",
                InvoicePrefix = "INV"
            };
            context.BusinessProfiles.Add(business);
            await context.SaveChangesAsync();
        }

        // 2. Tax Rates (6)
        (string Name, decimal Rate)[] taxSeeds =
        [
            ("GST 0%", 0m), ("GST 5%", 5m), ("GST 12%", 12m),
            ("GST 18%", 18m), ("GST 28%", 28m), ("Exempt 0%", 0m)
        ];
        foreach (var (name, rate) in taxSeeds)
        {
            if (!await context.TaxRates.AnyAsync(t => t.Name == name))
                context.TaxRates.Add(new TaxRate { Name = name, RatePercentage = rate, IsActive = true });
        }
        await context.SaveChangesAsync();

        // 3. Users: 1 Owner + 2 Analysts + 15 Customers
        await EnsureUserAsync(userManager, "owner@invoicepro.demo", "Demo@123", "Aarav Mehta (Business Owner)", RoleNames.BusinessOwner);
        await EnsureUserAsync(userManager, "analyst@invoicepro.demo", "Demo@123", "Priya Sharma (Financial Analyst)", RoleNames.Accountant);
        await EnsureUserAsync(userManager, "accountant@invoicepro.demo", "Demo@123", "Vikram Desai (Senior Accountant)", RoleNames.Accountant);

        (string Company, string State, string Address, string Phone)[] customerMeta =
        [
            ("Rohan Verma Enterprises", "29", "42 Indiranagar, Bengaluru, KA", "+91-9876543201"),
            ("TechNova Mumbai Pvt Ltd", "27", "BKC Tower B, Mumbai, MH", "+91-9820012302"),
            ("Apex Logistics India", "07", "Connaught Place, New Delhi, DL", "+91-9811012303"),
            ("BlueSky Retail Solutions", "33", "Anna Salai, Chennai, TN", "+91-9840012304"),
            ("Vertex Cloud Labs", "29", "Whitefield Tech Park, Bengaluru, KA", "+91-9880012305"),
            ("Crescent Foods Pvt Ltd", "24", "SG Highway, Ahmedabad, GJ", "+91-9825012306"),
            ("Orion Textiles Exports", "36", "HITEC City, Hyderabad, TS", "+91-9849012307"),
            ("Zenith Electronics Ltd", "29", "Electronic City, Bengaluru, KA", "+91-9900012308"),
            ("Nimbus Pharma Care", "27", "Andheri East, Mumbai, MH", "+91-9821012309"),
            ("Horizon Media Works", "07", "Saket District Centre, New Delhi, DL", "+91-9810012310"),
            ("Meridian Infra Projects", "33", "OMR Road, Chennai, TN", "+91-9841012311"),
            ("SilverLine Exports", "24", "Ring Road, Surat, GJ", "+91-9824012312"),
            ("Quantum Analytics LLP", "29", "Koramangala 4th Block, Bengaluru, KA", "+91-9901012313"),
            ("Saffron Hospitality Group", "27", "Koregaon Park, Pune, MH", "+91-9822012314"),
            ("Bharat Precision Tools", "36", "Banjara Hills, Hyderabad, TS", "+91-9848012315")
        ];

        for (var i = 1; i <= 15; i++)
        {
            var meta = customerMeta[i - 1];
            var email = $"customer{i}@invoicepro.demo";
            var user = await EnsureUserAsync(userManager, email, "Demo@123", meta.Company, RoleNames.Customer);

            if (user is not null && !await context.Customers.AnyAsync(c => c.Email == email))
            {
                context.Customers.Add(new Customer
                {
                    Name = meta.Company,
                    Email = email,
                    Phone = meta.Phone,
                    Gstin = $"{meta.State}AABCT{1000 + i}H1Z{i % 9}",
                    StateCode = meta.State,
                    BillingAddress = meta.Address,
                    CreditLimit = 500000m + (i * 50000m),
                    ApplicationUserId = user.Id
                });
            }
        }
        await context.SaveChangesAsync();

        // 4. Products / Services (20)
        var taxRates = await context.TaxRates.ToListAsync();
        (string Sku, string Name, string Hsn, decimal Price, decimal TaxPct)[] productSeeds =
        [
            ("DEMO-SVC-01", "Cloud Architecture Consulting", "998314", 25000m, 18m),
            ("DEMO-SVC-02", "Enterprise SaaS Annual License", "997331", 18000m, 18m),
            ("DEMO-SVC-03", "GST Compliance & Filing Audit", "998221", 8500m, 18m),
            ("DEMO-SVC-04", "ERP Integration & API Setup", "998313", 32000m, 18m),
            ("DEMO-SVC-05", "Monthly Managed DevOps Support", "998315", 14500m, 18m),
            ("DEMO-SVC-06", "Cybersecurity Vulnerability Scan", "998316", 12000m, 18m),
            ("DEMO-SVC-07", "Custom Razorpay/UPI Gateway Setup", "998314", 9500m, 18m),
            ("DEMO-SVC-08", "Corporate Finance Team Training", "999293", 15000m, 12m),
            ("DEMO-SVC-09", "Priority 24x7 SLA Support", "998313", 6500m, 5m),
            ("DEMO-SVC-10", "UI/UX Design System Package", "998391", 22000m, 18m),
            ("DEMO-HW-11", "Thermal POS Receipt Printer", "844332", 6800m, 28m),
            ("DEMO-HW-12", "Barcode Laser Scanner Pro", "847160", 4200m, 18m),
            ("DEMO-HW-13", "Smart Billing Terminal Kit", "847050", 19500m, 28m),
            ("DEMO-SVC-14", "Database Migration & Tuning", "998314", 16000m, 18m),
            ("DEMO-SVC-15", "Automated Backup & DR Setup", "998315", 11000m, 18m),
            ("DEMO-SVC-16", "AI Chatbot & RAG Onboarding", "998314", 28000m, 18m),
            ("DEMO-SVC-17", "Payroll & TDS Module Add-on", "997331", 7500m, 12m),
            ("DEMO-SVC-18", "Printed Tax Invoice Stationery", "482010", 1800m, 5m),
            ("DEMO-SVC-19", "GST Training E-Book Bundle", "490110", 1200m, 0m),
            ("DEMO-SVC-20", "Dedicated Account Manager", "998319", 20000m, 18m)
        ];

        foreach (var ps in productSeeds)
        {
            if (!await context.Products.AnyAsync(p => p.Sku == ps.Sku))
            {
                var prod = new Product { Sku = ps.Sku, Name = ps.Name, HsnSacCode = ps.Hsn, UnitPrice = ps.Price, IsActive = true };
                var rate = taxRates.FirstOrDefault(t => t.RatePercentage == ps.TaxPct);
                if (rate is not null)
                    prod.ProductTaxRates.Add(new ProductTaxRate { TaxRateId = rate.Id });
                context.Products.Add(prod);
            }
        }
        await context.SaveChangesAsync();

        // 5. Invoices (50: 20 Paid, 10 Pending, 8 Overdue, 5 PartiallyPaid, 5 Draft, 2 Cancelled) + 125+ Lines + 40+ Payments
        var demoCustomers = await context.Customers.Where(c => c.Email.EndsWith("@invoicepro.demo")).OrderBy(c => c.Email).ToListAsync();
        var demoProducts = await context.Products.Where(p => p.Sku.StartsWith("DEMO-")).Include(p => p.ProductTaxRates).ThenInclude(pt => pt.TaxRate).ToListAsync();

        if (!await context.Invoices.AnyAsync(i => i.InvoiceNumber.StartsWith("INV-D2026-")))
        {
            var now = DateTime.UtcNow.Date;
            InvoiceStatus[] plan =
            [
                .. Enumerable.Repeat(InvoiceStatus.Paid, 20),
                .. Enumerable.Repeat(InvoiceStatus.Issued, 10),
                .. Enumerable.Repeat(InvoiceStatus.Overdue, 8),
                .. Enumerable.Repeat(InvoiceStatus.PartiallyPaid, 5),
                .. Enumerable.Repeat(InvoiceStatus.Draft, 5),
                .. Enumerable.Repeat(InvoiceStatus.Cancelled, 2)
            ];

            var paymentCounter = 1;
            for (var idx = 0; idx < plan.Length; idx++)
            {
                var status = plan[idx];
                var cust = demoCustomers[idx % demoCustomers.Count];
                var monthsAgo = 5 - (idx % 6);
                var issueDate = status == InvoiceStatus.Overdue
                    ? now.AddDays(-(35 + (idx % 45)))
                    : new DateTime(now.Year, now.Month, 1).AddMonths(-monthsAgo).AddDays((idx % 18) + 1);
                var dueDate = status == InvoiceStatus.Issued
                    ? now.AddDays(10 + (idx % 20))
                    : issueDate.AddDays(30);

                var inv = new Invoice
                {
                    InvoiceNumber = $"INV-D2026-{(idx + 1):D4}",
                    CustomerId = cust.Id,
                    IssueDate = issueDate,
                    DueDate = dueDate,
                    Status = status,
                    Notes = $"Demo {status} GST invoice for {cust.Name}"
                };

                var lineCount = (idx % 2 == 0) ? 3 : 2;
                for (var l = 0; l < lineCount; l++)
                {
                    var prod = demoProducts[(idx * 3 + l) % demoProducts.Count];
                    var qty = (decimal)((idx + l) % 3 + 1);
                    var ratePct = prod.ProductTaxRates.Sum(pt => pt.TaxRate.RatePercentage);
                    var gst = GstCalculator.CalculateLineTax(prod.UnitPrice, qty, ratePct, business.StateCode, cust.StateCode);

                    inv.Lines.Add(new InvoiceLine
                    {
                        ProductId = prod.Id,
                        ProductNameSnapshot = prod.Name,
                        HsnSacSnapshot = prod.HsnSacCode,
                        UnitPriceSnapshot = prod.UnitPrice,
                        CgstRateSnapshot = gst.CgstRate,
                        SgstRateSnapshot = gst.SgstRate,
                        IgstRateSnapshot = gst.IgstRate,
                        Quantity = qty,
                        TaxableAmount = gst.TaxableAmount,
                        CgstAmount = gst.CgstAmount,
                        SgstAmount = gst.SgstAmount,
                        IgstAmount = gst.IgstAmount,
                        LineTotal = gst.LineTotal
                    });
                }

                inv.SubTotal = MoneyHelper.Round(inv.Lines.Sum(x => x.TaxableAmount));
                inv.TotalCgst = MoneyHelper.Round(inv.Lines.Sum(x => x.CgstAmount));
                inv.TotalSgst = MoneyHelper.Round(inv.Lines.Sum(x => x.SgstAmount));
                inv.TotalIgst = MoneyHelper.Round(inv.Lines.Sum(x => x.IgstAmount));
                inv.TotalTax = MoneyHelper.Round(inv.TotalCgst + inv.TotalSgst + inv.TotalIgst);
                inv.GrandTotal = MoneyHelper.Round(inv.SubTotal + inv.TotalTax);

                if (status == InvoiceStatus.Paid)
                {
                    inv.AmountPaid = inv.GrandTotal;
                    inv.BalanceDue = 0m;
                    if (idx < 4) // Split into 2 multiple payments
                    {
                        var part1 = MoneyHelper.Round(inv.GrandTotal * 0.6m);
                        var part2 = MoneyHelper.Round(inv.GrandTotal - part1);
                        inv.Payments.Add(new Payment { PaymentNumber = $"PAY-D-{paymentCounter++:D4}", PaymentDate = issueDate.AddDays(3), Amount = part1, PaymentMethod = PaymentMethod.Upi, Status = PaymentStatus.Completed, ReferenceNumber = $"UPI{1000 + paymentCounter}", IdempotencyKey = $"demo-pay-{paymentCounter}" });
                        inv.Payments.Add(new Payment { PaymentNumber = $"PAY-D-{paymentCounter++:D4}", PaymentDate = issueDate.AddDays(9), Amount = part2, PaymentMethod = PaymentMethod.BankTransfer, Status = PaymentStatus.Completed, ReferenceNumber = $"NEFT{2000 + paymentCounter}", IdempotencyKey = $"demo-pay-{paymentCounter}" });
                    }
                    else
                    {
                        inv.Payments.Add(new Payment { PaymentNumber = $"PAY-D-{paymentCounter++:D4}", PaymentDate = issueDate.AddDays(5), Amount = inv.GrandTotal, PaymentMethod = (PaymentMethod)(idx % 4), Status = PaymentStatus.Completed, ReferenceNumber = $"TXN{3000 + paymentCounter}", IdempotencyKey = $"demo-pay-{paymentCounter}" });
                    }
                }
                else if (status == InvoiceStatus.PartiallyPaid)
                {
                    var partial = MoneyHelper.Round(inv.GrandTotal * 0.45m);
                    inv.AmountPaid = partial;
                    inv.BalanceDue = MoneyHelper.Round(inv.GrandTotal - partial);
                    inv.Payments.Add(new Payment { PaymentNumber = $"PAY-D-{paymentCounter++:D4}", PaymentDate = issueDate.AddDays(6), Amount = partial, PaymentMethod = PaymentMethod.Upi, Status = PaymentStatus.Completed, ReferenceNumber = $"UPI{4000 + paymentCounter}", IdempotencyKey = $"demo-pay-{paymentCounter}" });
                }
                else if (status == InvoiceStatus.Cancelled)
                {
                    inv.AmountPaid = 0m;
                    inv.BalanceDue = 0m;
                }
                else
                {
                    inv.AmountPaid = 0m;
                    inv.BalanceDue = inv.GrandTotal;
                    if (idx == 20)
                        inv.Payments.Add(new Payment { PaymentNumber = $"PAY-D-{paymentCounter++:D4}", PaymentDate = issueDate.AddDays(2), Amount = MoneyHelper.Round(inv.GrandTotal * 0.5m), PaymentMethod = PaymentMethod.Card, Status = PaymentStatus.Pending, ReferenceNumber = "AUTH-PEND", IdempotencyKey = $"demo-pay-{paymentCounter}" });
                    else if (idx == 21)
                        inv.Payments.Add(new Payment { PaymentNumber = $"PAY-D-{paymentCounter++:D4}", PaymentDate = issueDate.AddDays(2), Amount = MoneyHelper.Round(inv.GrandTotal * 0.5m), PaymentMethod = PaymentMethod.Card, Status = PaymentStatus.Failed, ReferenceNumber = "DECLINED", IdempotencyKey = $"demo-pay-{paymentCounter}" });
                    else if (idx == 22)
                        inv.Payments.Add(new Payment { PaymentNumber = $"PAY-D-{paymentCounter++:D4}", PaymentDate = issueDate.AddDays(4), Amount = 1500m, PaymentMethod = PaymentMethod.BankTransfer, Status = PaymentStatus.Refunded, ReferenceNumber = "REFUND-01", IdempotencyKey = $"demo-pay-{paymentCounter}" });
                }

                context.Invoices.Add(inv);
            }
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded 50 demo invoices, lines, and payments.");
        }

        // 6. Notifications (30)
        if (await context.Notifications.CountAsync() < 30)
        {
            for (var n = 1; n <= 15; n++)
            {
                context.Notifications.Add(new Notification
                {
                    TargetRole = RoleNames.BusinessOwner,
                    Title = $"[Demo] Monthly GST & Cashflow Alert #{n}",
                    Message = $"Invoice INV-D2026-{n:D4} status updated. Review receivables summary.",
                    Severity = n % 3 == 0 ? "Warning" : "Info"
                });
            }
            for (var n = 0; n < demoCustomers.Count; n++)
            {
                context.Notifications.Add(new Notification
                {
                    TargetRole = RoleNames.Customer,
                    CustomerId = demoCustomers[n].Id,
                    Title = "[Demo] Invoice Statement Ready",
                    Message = $"Your latest GST invoice and payment summary are available in the Customer Portal.",
                    Severity = "Info"
                });
            }
            await context.SaveChangesAsync();
        }

        // 7. Recurring Invoices (5)
        if (await context.RecurringInvoices.CountAsync() < 5)
        {
            for (var r = 0; r < 5; r++)
            {
                var cust = demoCustomers[r];
                context.RecurringInvoices.Add(new RecurringInvoice
                {
                    CustomerId = cust.Id,
                    TemplateName = $"[Demo] Monthly Cloud Retainer — {cust.Name}",
                    Frequency = r % 2 == 0 ? "Monthly" : "Quarterly",
                    EstimatedAmount = 29500m + (r * 5000m),
                    NextRunDate = DateTime.UtcNow.Date.AddDays(7 + r * 5),
                    IsActive = true
                });
            }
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
