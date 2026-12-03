using System.Security.Claims;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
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
        {
            return View(new CustomerPortalViewModel());
        }

        var invoices = await invoiceService.GetPagedAsync(null, null, customer.Id, 1, AppConstants.MaxPageSize, cancellationToken);
        var onlinePayFlag = configuration.GetValue<bool>($"FeatureManagement:{FeatureFlags.EnableOnlinePaymentLinks}", true);

        var vm = new CustomerPortalViewModel
        {
            Customer = customer,
            Invoices = invoices.Items,
            TotalBilled = invoices.Items.Sum(i => i.GrandTotal),
            TotalPaid = invoices.Items.Sum(i => i.AmountPaid),
            OutstandingBalance = invoices.Items.Sum(i => i.BalanceDue),
            OnlinePaymentEnabled = onlinePayFlag
        };

        return View(vm);
    }
}
