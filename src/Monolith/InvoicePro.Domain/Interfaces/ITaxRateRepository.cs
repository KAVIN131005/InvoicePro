using InvoicePro.Domain.Entities;

namespace InvoicePro.Domain.Interfaces;

public interface ITaxRateRepository : IRepository<TaxRate>
{
    Task<IReadOnlyList<TaxRate>> GetActiveRatesAsync(CancellationToken cancellationToken = default);
}
