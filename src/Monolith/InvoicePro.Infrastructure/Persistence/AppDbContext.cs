using InvoicePro.Application.DTOs;
using InvoicePro.Domain.Entities;
using InvoicePro.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InvoicePro.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<BusinessProfile> BusinessProfiles => Set<BusinessProfile>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<TaxRate> TaxRates => Set<TaxRate>();
    public DbSet<ProductTaxRate> ProductTaxRates => Set<ProductTaxRate>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<InvoiceAuditLog> InvoiceAuditLogs => Set<InvoiceAuditLog>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<RecurringInvoice> RecurringInvoices => Set<RecurringInvoice>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<BusinessProfile>(e =>
        {
            e.Property(x => x.BusinessName).HasMaxLength(200).IsRequired();
            e.Property(x => x.Gstin).HasMaxLength(15).IsRequired();
            e.Property(x => x.StateCode).HasMaxLength(10).IsRequired();
            e.Property(x => x.InvoicePrefix).HasMaxLength(10).IsRequired();
        });

        builder.Entity<Customer>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.Email).HasMaxLength(200).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(20).IsRequired();
            e.Property(x => x.Gstin).HasMaxLength(15);
            e.Property(x => x.StateCode).HasMaxLength(10).IsRequired();
            e.Property(x => x.BillingAddress).HasMaxLength(500).IsRequired();
            e.Property(x => x.CreditLimit).HasPrecision(18, 2);

            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.Name);
        });

        builder.Entity<Product>(e =>
        {
            e.Property(x => x.Sku).HasMaxLength(50).IsRequired();
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.HsnSacCode).HasMaxLength(20).IsRequired();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);

            e.HasIndex(x => x.Sku).IsUnique();
            e.HasIndex(x => x.Name);
        });

        builder.Entity<TaxRate>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.RatePercentage).HasPrecision(5, 2);
        });

        builder.Entity<ProductTaxRate>(e =>
        {
            e.HasKey(x => new { x.ProductId, x.TaxRateId });
            e.HasOne(x => x.Product)
                .WithMany(p => p.ProductTaxRates)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.TaxRate)
                .WithMany(t => t.ProductTaxRates)
                .HasForeignKey(x => x.TaxRateId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Invoice>(e =>
        {
            e.ToTable("Invoices", tb => tb.HasTrigger("tr_Invoice_AuditLog"));
            e.Property(x => x.InvoiceNumber).HasMaxLength(30).IsRequired();
            e.Property(x => x.SubTotal).HasPrecision(18, 2);
            e.Property(x => x.TotalCgst).HasPrecision(18, 2);
            e.Property(x => x.TotalSgst).HasPrecision(18, 2);
            e.Property(x => x.TotalIgst).HasPrecision(18, 2);
            e.Property(x => x.TotalTax).HasPrecision(18, 2);
            e.Property(x => x.GrandTotal).HasPrecision(18, 2);
            e.Property(x => x.AmountPaid).HasPrecision(18, 2);
            e.Property(x => x.BalanceDue).HasPrecision(18, 2);

            e.HasIndex(x => x.InvoiceNumber).IsUnique();
            e.HasIndex(x => new { x.Status, x.DueDate });

            e.HasOne(x => x.Customer)
                .WithMany(c => c.Invoices)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<InvoiceLine>(e =>
        {
            e.Property(x => x.ProductNameSnapshot).HasMaxLength(200).IsRequired();
            e.Property(x => x.HsnSacSnapshot).HasMaxLength(20).IsRequired();
            e.Property(x => x.UnitPriceSnapshot).HasPrecision(18, 2);
            e.Property(x => x.CgstRateSnapshot).HasPrecision(5, 2);
            e.Property(x => x.SgstRateSnapshot).HasPrecision(5, 2);
            e.Property(x => x.IgstRateSnapshot).HasPrecision(5, 2);
            e.Property(x => x.Quantity).HasPrecision(18, 2);
            e.Property(x => x.TaxableAmount).HasPrecision(18, 2);
            e.Property(x => x.CgstAmount).HasPrecision(18, 2);
            e.Property(x => x.SgstAmount).HasPrecision(18, 2);
            e.Property(x => x.IgstAmount).HasPrecision(18, 2);
            e.Property(x => x.LineTotal).HasPrecision(18, 2);

            e.HasOne(x => x.Invoice)
                .WithMany(i => i.Lines)
                .HasForeignKey(x => x.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Product)
                .WithMany(p => p.InvoiceLines)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Payment>(e =>
        {
            e.Property(x => x.PaymentNumber).HasMaxLength(30).IsRequired();
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.Property(x => x.IdempotencyKey).HasMaxLength(100).IsRequired();
            e.Property(x => x.ReferenceNumber).HasMaxLength(100);

            e.HasIndex(x => x.PaymentNumber).IsUnique();
            e.HasIndex(x => x.IdempotencyKey).IsUnique();

            e.HasOne(x => x.Invoice)
                .WithMany(i => i.Payments)
                .HasForeignKey(x => x.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<InvoiceAuditLog>(e =>
        {
            e.HasKey(x => x.AuditId);
            e.Property(x => x.InvoiceNumber).HasMaxLength(30).IsRequired();
            e.Property(x => x.ActionType).HasMaxLength(20).IsRequired();
            e.Property(x => x.OldStatus).HasMaxLength(30).IsRequired();
            e.Property(x => x.NewStatus).HasMaxLength(30).IsRequired();
            e.Property(x => x.GrandTotal).HasPrecision(18, 2);
            e.Property(x => x.BalanceDue).HasPrecision(18, 2);
        });

        builder.Entity<Notification>(e =>
        {
            e.Property(x => x.TargetRole).HasMaxLength(50).IsRequired();
            e.Property(x => x.Title).HasMaxLength(150).IsRequired();
            e.Property(x => x.Message).HasMaxLength(500).IsRequired();
            e.Property(x => x.Severity).HasMaxLength(20).IsRequired();
        });

        builder.Entity<RecurringInvoice>(e =>
        {
            e.Property(x => x.TemplateName).HasMaxLength(150).IsRequired();
            e.Property(x => x.Frequency).HasMaxLength(30).IsRequired();
            e.Property(x => x.EstimatedAmount).HasPrecision(18, 2);
            e.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Cascade);
        });

        // Keyless DTOs for SQL View and Stored Procedure mapping
        builder.Entity<ReceivablesAgeingDto>().HasNoKey().ToView("vw_ReceivablesAgeing");
        builder.Entity<CustomerLedgerSummaryDto>().HasNoKey().ToView(null);
    }
}
