using InvoicePro.Domain.Entities;

namespace InvoicePro.Domain.Interfaces;

public interface IPaymentRepository : IRepository<Payment>
{
    Task<Payment?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Payment>> GetByInvoiceIdAsync(Guid invoiceId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Payment>> GetRecentWithInvoiceAsync(int take = 100, CancellationToken cancellationToken = default);
    Task<string> GenerateNextPaymentNumberAsync(CancellationToken cancellationToken = default);
}
