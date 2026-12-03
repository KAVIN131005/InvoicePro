using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
using InvoicePro.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvoicePro.Web.Controllers;

[Authorize(Roles = RoleNames.StaffRoles)]
public sealed class ReportsController(
    IReportService reportService,
    IInvoiceService invoiceService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var ageing = await reportService.GetReceivablesAgeingAsync(cancellationToken);
        var invoices = await invoiceService.GetPagedAsync(null, null, null, 1, AppConstants.MaxPageSize, cancellationToken);

        var vm = new ReportsViewModel
        {
            TotalBilled = invoices.Items.Sum(i => i.GrandTotal),
            TotalCollected = invoices.Items.Sum(i => i.AmountPaid),
            TotalOutstanding = invoices.Items.Sum(i => i.BalanceDue),
            AgeingRows = ageing,
            Invoices = invoices.Items
        };
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Ageing(CancellationToken cancellationToken)
    {
        var ageing = await reportService.GetReceivablesAgeingAsync(cancellationToken);
        return View(ageing);
    }

    [HttpGet]
    public async Task<IActionResult> ExportLedgerCsv(CancellationToken cancellationToken)
    {
        var bytes = await reportService.ExportLedgerCsvAsync(cancellationToken);
        var fileName = $"invoicepro-ledger-{DateTime.UtcNow:yyyyMMddHHmmss}.csv";
        return File(bytes, "text/csv", fileName);
    }
}
