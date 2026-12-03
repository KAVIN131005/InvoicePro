using InvoicePro.Domain.Entities;

namespace InvoicePro.Domain.Interfaces;

public interface IBusinessProfileRepository : IRepository<BusinessProfile>
{
    Task<BusinessProfile?> GetPrimaryProfileAsync(CancellationToken cancellationToken = default);
}
