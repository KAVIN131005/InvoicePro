using InvoicePro.Application.DTOs;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
using InvoicePro.Web.Constants;
using InvoicePro.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvoicePro.Web.Controllers;

[Authorize(Roles = RoleNames.StaffRoles)]
public sealed class PaymentsController(
    IPaymentService paymentService,
    IInvoiceService invoiceService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var payments = await paymentService.GetRecentAsync(100, cancellationToken);
        var invoices = await invoiceService.GetPagedAsync(null, null, null, 1, AppConstants.MaxPageSize, cancellationToken);

        var vm = new PaymentsPageViewModel
        {
            Payments = payments,
            OpenInvoices = invoices.Items.Where(i => i.BalanceDue > 0).ToList()
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Record([Bind(Prefix = "NewPayment")] RecordPaymentViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please enter a valid payment amount and invoice.";
            return RedirectToAction(nameof(Index));
        }

        var res = await paymentService.RecordPaymentAsync(
            new RecordPaymentRequest(
                model.InvoiceId,
                model.Amount,
                model.PaymentMethod,
                model.PaymentDate,
                model.ReferenceNumber,
                Guid.NewGuid().ToString("N"),
                model.Notes),
            cancellationToken);

        if (!res.IsSuccess)
            TempData["Error"] = res.ErrorMessage;
        else
            TempData["Success"] = UiText.MsgPaymentRecorded;

        return RedirectToAction(nameof(Index));
    }
}
