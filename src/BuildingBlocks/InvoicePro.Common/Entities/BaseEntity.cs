namespace InvoicePro.Common.Entities;

/// <summary>
/// Base entity with audit timestamps shared across Domain and Microservice entities.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}
