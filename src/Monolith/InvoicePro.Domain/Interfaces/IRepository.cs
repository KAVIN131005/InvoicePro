using System.Linq.Expressions;
using InvoicePro.Common.Entities;

namespace InvoicePro.Domain.Interfaces;

/// <summary>
/// Generic repository contract following SOLID Interface Segregation & Dependency Inversion.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    void Update(T entity);
    void Remove(T entity);
}
