using InvoicePro.Common.Entities;
using Microsoft.EntityFrameworkCore;

namespace InvoiceService.API.Data;

public sealed class ProductCatalogueItem : BaseEntity
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string HsnSacCode { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal GstRatePercentage { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class InvoiceRecord : BaseEntity
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerStateCode { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Issued";
    public decimal SubTotal { get; set; }
    public decimal TotalTax { get; set; }
    public decimal GrandTotal { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal BalanceDue { get; set; }
}

public sealed class InvoiceDbContext(DbContextOptions<InvoiceDbContext> options) : DbContext(options)
{
    public DbSet<ProductCatalogueItem> Products => Set<ProductCatalogueItem>();
    public DbSet<InvoiceRecord> Invoices => Set<InvoiceRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductCatalogueItem>(e =>
        {
            e.Property(x => x.Sku).HasMaxLength(50).IsRequired();
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.GstRatePercentage).HasPrecision(5, 2);
            e.HasIndex(x => x.Sku).IsUnique();
        });

        modelBuilder.Entity<InvoiceRecord>(e =>
        {
            e.Property(x => x.InvoiceNumber).HasMaxLength(30).IsRequired();
            e.Property(x => x.SubTotal).HasPrecision(18, 2);
            e.Property(x => x.TotalTax).HasPrecision(18, 2);
            e.Property(x => x.GrandTotal).HasPrecision(18, 2);
            e.Property(x => x.AmountPaid).HasPrecision(18, 2);
            e.Property(x => x.BalanceDue).HasPrecision(18, 2);
            e.HasIndex(x => x.InvoiceNumber).IsUnique();
        });
    }
}
