using System.Text;
using InvoicePro.Application.DTOs;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
using InvoicePro.Domain.Interfaces;

namespace InvoicePro.Application.Services;

public sealed class ReportService(
    IReportRepository reportRepository,
    IInvoiceRepository invoiceRepository) : IReportService
{
    public Task<IReadOnlyList<ReceivablesAgeingDto>> GetReceivablesAgeingAsync(CancellationToken cancellationToken = default) =>
        reportRepository.GetReceivablesAgeingAsync(cancellationToken);

    public Task<CustomerLedgerSummaryDto?> GetCustomerLedgerSummaryAsync(Guid customerId, CancellationToken cancellationToken = default) =>
        reportRepository.GetCustomerLedgerSummaryAsync(customerId, cancellationToken);

    public async Task<byte[]> ExportLedgerCsvAsync(CancellationToken cancellationToken = default)
    {
        var paged = await invoiceRepository.SearchPagedAsync(null, null, null, 1, AppConstants.MaxPageSize, cancellationToken);
        var sb = new StringBuilder();
        sb.AppendLine("InvoiceNumber,CustomerName,IssueDate,DueDate,Status,SubTotal,TotalTax,GrandTotal,AmountPaid,BalanceDue");

        foreach (var inv in paged.Items)
        {
            var customerName = EscapeCsv(inv.Customer?.Name ?? string.Empty);
            sb.AppendLine(string.Join(",",
                EscapeCsv(inv.InvoiceNumber),
                customerName,
                inv.IssueDate.ToString("yyyy-MM-dd"),
                inv.DueDate.ToString("yyyy-MM-dd"),
                inv.Status.ToString(),
                inv.SubTotal.ToString("F2"),
                inv.TotalTax.ToString("F2"),
                inv.GrandTotal.ToString("F2"),
                inv.AmountPaid.ToString("F2"),
                inv.BalanceDue.ToString("F2")));
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
