using InvoicePro.Common.Models;
using InvoicePro.Domain.Entities;

namespace InvoicePro.Domain.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<PagedResult<Product>> SearchPagedAsync(string? searchTerm, bool activeOnly, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Product?> GetWithTaxRatesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetAllActiveWithTaxRatesAsync(CancellationToken cancellationToken = default);
    Task<bool> SkuExistsAsync(string sku, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
