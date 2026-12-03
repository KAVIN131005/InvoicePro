namespace InvoicePro.Domain.Entities;

/// <summary>
/// Join entity for Many-to-Many relationship between Product and TaxRate.
/// </summary>
public class ProductTaxRate
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public Guid TaxRateId { get; set; }
    public TaxRate TaxRate { get; set; } = null!;
}
