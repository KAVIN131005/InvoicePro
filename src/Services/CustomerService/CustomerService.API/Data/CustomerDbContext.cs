using InvoicePro.Common.Entities;
using Microsoft.EntityFrameworkCore;

namespace CustomerService.API.Data;

public sealed class CustomerRecord : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Gstin { get; set; }
    public string StateCode { get; set; } = string.Empty;
    public string BillingAddress { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
}

public sealed class CustomerDbContext(DbContextOptions<CustomerDbContext> options) : DbContext(options)
{
    public DbSet<CustomerRecord> Customers => Set<CustomerRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CustomerRecord>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.Email).HasMaxLength(200).IsRequired();
            e.Property(x => x.StateCode).HasMaxLength(10).IsRequired();
            e.Property(x => x.CreditLimit).HasPrecision(18, 2);
            e.HasIndex(x => x.Email).IsUnique();
        });
    }
}
