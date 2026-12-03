using InvoicePro.Common.Entities;

namespace InvoicePro.Domain.Entities;

public class BusinessProfile : BaseEntity
{
    public string BusinessName { get; set; } = string.Empty;
    public string Gstin { get; set; } = string.Empty;
    public string StateCode { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string InvoicePrefix { get; set; } = "INV";
}
