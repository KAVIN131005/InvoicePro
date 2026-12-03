namespace InvoicePro.Application.DTOs;

public sealed record ReceivablesAgeingDto(
    Guid CustomerId,
    string CustomerName,
    string Email,
    int OpenInvoicesCount,
    decimal CurrentDue,
    decimal Days1To30,
    decimal Days31To60,
    decimal Days61To90,
    decimal Over90Days,
    decimal TotalOutstanding);

public sealed record CustomerLedgerSummaryDto(
    Guid CustomerId,
    string CustomerName,
    int TotalInvoices,
    decimal TotalBilled,
    decimal TotalPaid,
    decimal OutstandingBalance);
