using System.Security.Claims;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
using InvoicePro.Domain.Enums;
using InvoicePro.Security.Extensions;
using InvoicePro.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvoicePro.Web.Controllers;

[Authorize(Roles = RoleNames.Customer)]
public sealed class PortalController(
    ICustomerService customerService,
    IInvoiceService invoiceService,
    IConfiguration configuration) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var customer = await customerService.GetByApplicationUserIdAsync(userId, cancellationToken);
        if (customer is null)
            return View(new CustomerPortalViewModel());

        var paged = await invoiceService.GetPagedAsync(null, null, customer.Id, 1, AppConstants.MaxPageSize, cancellationToken);
        var invoices = paged.Items;
        var payments = new List<InvoicePro.Application.DTOs.PaymentDto>();
        foreach (var inv in invoices)
        {
            var detail = await invoiceService.GetByIdAsync(inv.Id, cancellationToken);
            if (detail.IsSuccess && detail.Value is not null)
                payments.AddRange(detail.Value.Payments);
        }

        var onlinePayFlag = configuration.GetValue<bool>($"FeatureManagement:{FeatureFlags.EnableOnlinePaymentLinks}", true);

        var vm = new CustomerPortalViewModel
        {
            Customer = customer,
            TotalInvoices = invoices.Count,
            PaidInvoices = invoices.Count(i => i.Status == InvoiceStatus.Paid),
            PendingInvoices = invoices.Count(i => i.BalanceDue > 0 && i.Status != InvoiceStatus.Cancelled),
            Invoices = invoices,
            Payments = payments.OrderByDescending(p => p.PaymentDate).ToList(),
            TotalBilled = invoices.Where(i => i.Status != InvoiceStatus.Cancelled).Sum(i => i.GrandTotal),
            TotalPaid = invoices.Sum(i => i.AmountPaid),
            OutstandingBalance = invoices.Sum(i => i.BalanceDue),
            OverdueAmount = invoices.Where(i => i.Status == InvoiceStatus.Overdue).Sum(i => i.BalanceDue),
            OnlinePaymentEnabled = onlinePayFlag
        };

        return View(vm);
    }
}
