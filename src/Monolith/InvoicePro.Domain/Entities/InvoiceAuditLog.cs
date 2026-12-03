namespace InvoicePro.Domain.Entities;

/// <summary>
/// Audit trail populated by the SQL Server trigger tr_Invoice_AuditLog.
/// </summary>
public class InvoiceAuditLog
{
    public long AuditId { get; set; }
    public Guid InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string ActionType { get; set; } = string.Empty;
    public string OldStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public decimal GrandTotal { get; set; }
    public decimal BalanceDue { get; set; }
    public DateTime ChangedAtUtc { get; set; }
}
