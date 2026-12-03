using InvoicePro.Common.Entities;

namespace InvoicePro.Domain.Entities;

public class Customer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Gstin { get; set; }
    public string StateCode { get; set; } = string.Empty;
    public string BillingAddress { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
    public string? ApplicationUserId { get; set; }

    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
