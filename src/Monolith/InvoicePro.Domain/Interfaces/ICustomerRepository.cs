using InvoicePro.Common.Models;
using InvoicePro.Domain.Entities;

namespace InvoicePro.Domain.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<PagedResult<Customer>> SearchPagedAsync(string? searchTerm, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<Customer?> GetByApplicationUserIdAsync(string userId, CancellationToken cancellationToken = default);
}
