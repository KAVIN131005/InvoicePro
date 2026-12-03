using InvoicePro.Common.Entities;

namespace InvoicePro.Domain.Entities;

public class TaxRate : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal RatePercentage { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<ProductTaxRate> ProductTaxRates { get; set; } = new List<ProductTaxRate>();
}
