using InvoicePro.Common.Entities;

namespace InvoicePro.Domain.Entities;

public class Product : BaseEntity
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string HsnSacCode { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<ProductTaxRate> ProductTaxRates { get; set; } = new List<ProductTaxRate>();
    public ICollection<InvoiceLine> InvoiceLines { get; set; } = new List<InvoiceLine>();
}
