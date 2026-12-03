using InvoicePro.Common.Models;
using InvoicePro.Domain.Entities;
using InvoicePro.Domain.Interfaces;
using InvoicePro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InvoicePro.Infrastructure.Repositories;

public sealed class CustomerRepository(AppDbContext context)
    : Repository<Customer>(context), ICustomerRepository
{
    public async Task<PagedResult<Customer>> SearchPagedAsync(string? searchTerm, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(c => c.Name.Contains(term) || c.Email.Contains(term) || (c.Gstin != null && c.Gstin.Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(c => c.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Customer> { Items = items, TotalCount = total, PageNumber = pageNumber, PageSize = pageSize };
    }

    public async Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return await DbSet.AnyAsync(c => c.Email == normalized && (!excludeId.HasValue || c.Id != excludeId.Value), cancellationToken);
    }

    public Task<Customer?> GetByApplicationUserIdAsync(string userId, CancellationToken cancellationToken = default) =>
        DbSet.AsNoTracking().FirstOrDefaultAsync(c => c.ApplicationUserId == userId, cancellationToken);
}

public sealed class ProductRepository(AppDbContext context)
    : Repository<Product>(context), IProductRepository
{
    public async Task<PagedResult<Product>> SearchPagedAsync(string? searchTerm, bool activeOnly, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = DbSet.Include(p => p.ProductTaxRates).ThenInclude(pt => pt.TaxRate).AsNoTracking();
        if (activeOnly)
            query = query.Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Sku.Contains(term) || p.HsnSacCode.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(p => p.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Product> { Items = items, TotalCount = total, PageNumber = pageNumber, PageSize = pageSize };
    }

    public Task<Product?> GetWithTaxRatesAsync(Guid id, CancellationToken cancellationToken = default) =>
        DbSet.Include(p => p.ProductTaxRates).ThenInclude(pt => pt.TaxRate)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Product>> GetAllActiveWithTaxRatesAsync(CancellationToken cancellationToken = default) =>
        await DbSet.Include(p => p.ProductTaxRates).ThenInclude(pt => pt.TaxRate)
            .Where(p => p.IsActive)
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);

    public Task<bool> SkuExistsAsync(string sku, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = sku.Trim().ToUpperInvariant();
        return DbSet.AnyAsync(p => p.Sku == normalized && (!excludeId.HasValue || p.Id != excludeId.Value), cancellationToken);
    }
}

public sealed class TaxRateRepository(AppDbContext context)
    : Repository<TaxRate>(context), ITaxRateRepository
{
    public async Task<IReadOnlyList<TaxRate>> GetActiveRatesAsync(CancellationToken cancellationToken = default) =>
        await DbSet.Where(t => t.IsActive).AsNoTracking().OrderBy(t => t.RatePercentage).ToListAsync(cancellationToken);
}

public sealed class BusinessProfileRepository(AppDbContext context)
    : Repository<BusinessProfile>(context), IBusinessProfileRepository
{
    public Task<BusinessProfile?> GetPrimaryProfileAsync(CancellationToken cancellationToken = default) =>
        DbSet.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
}
