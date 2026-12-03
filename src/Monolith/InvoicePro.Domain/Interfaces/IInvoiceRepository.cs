using InvoicePro.Common.Models;
using InvoicePro.Domain.Entities;
using InvoicePro.Domain.Enums;

namespace InvoicePro.Domain.Interfaces;

public interface IInvoiceRepository : IRepository<Invoice>
{
    Task<Invoice?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<Invoice>> SearchPagedAsync(string? searchTerm, InvoiceStatus? status, Guid? customerId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Invoice>> GetOverdueInvoicesAsync(DateTime asOfDateUtc, CancellationToken cancellationToken = default);
    Task<string> GenerateNextInvoiceNumberAsync(string prefix, CancellationToken cancellationToken = default);
}
