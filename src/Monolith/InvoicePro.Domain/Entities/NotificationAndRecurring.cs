using InvoicePro.Common.Entities;

namespace InvoicePro.Domain.Entities;

public class Notification : BaseEntity
{
    public string TargetRole { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Severity { get; set; } = "Info";
    public bool IsRead { get; set; }
}

public class RecurringInvoice : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public string TemplateName { get; set; } = string.Empty;
    public string Frequency { get; set; } = "Monthly";
    public decimal EstimatedAmount { get; set; }
    public DateTime NextRunDate { get; set; }
    public bool IsActive { get; set; } = true;
}
