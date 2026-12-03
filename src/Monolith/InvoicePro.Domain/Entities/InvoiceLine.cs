using InvoicePro.Common.Entities;

namespace InvoicePro.Domain.Entities;

/// <summary>
/// Invoice line item preserving historical product price and GST rate snapshots.
/// </summary>
public class InvoiceLine : BaseEntity
{
    public Guid InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    // Historical snapshots
    public string ProductNameSnapshot { get; set; } = string.Empty;
    public string HsnSacSnapshot { get; set; } = string.Empty;
    public decimal UnitPriceSnapshot { get; set; }
    public decimal CgstRateSnapshot { get; set; }
    public decimal SgstRateSnapshot { get; set; }
    public decimal IgstRateSnapshot { get; set; }

    public decimal Quantity { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal CgstAmount { get; set; }
    public decimal SgstAmount { get; set; }
    public decimal IgstAmount { get; set; }
    public decimal LineTotal { get; set; }
}
