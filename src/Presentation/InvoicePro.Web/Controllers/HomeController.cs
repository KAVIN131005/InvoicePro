using System.Globalization;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
using InvoicePro.Domain.Enums;
using InvoicePro.Web.Constants;
using InvoicePro.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvoicePro.Web.Controllers;

[Authorize]
public sealed class HomeController(
    ICustomerService customerService,
    IProductService productService,
    IInvoiceService invoiceService,
    IPaymentService paymentService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        if (User.IsInRole(RoleNames.Customer))
            return RedirectToAction("Index", RouteNames.Portal);

        var customers = await customerService.GetPagedAsync(null, 1, 1, cancellationToken);
        var products = await productService.GetPagedAsync(null, true, 1, 1, cancellationToken);
        var invoices = await invoiceService.GetPagedAsync(null, null, null, 1, AppConstants.MaxPageSize, cancellationToken);
        var payments = await paymentService.GetRecentAsync(200, cancellationToken);
        var overdue = await invoiceService.GetOverdueAsync(cancellationToken);

        var now = DateTime.UtcNow;
        var startMonth = new DateTime(now.Year, now.Month, 1).AddMonths(-5);
        var labels = new List<string>(6);
        var monthlyRevenue = new List<decimal>(6);
        var monthlyCollected = new List<decimal>(6);

        for (var i = 0; i < 6; i++)
        {
            var month = startMonth.AddMonths(i);
            labels.Add(month.ToString("MMM yyyy", CultureInfo.InvariantCulture));
            monthlyRevenue.Add(invoices.Items
                .Where(inv => inv.IssueDate.Year == month.Year && inv.IssueDate.Month == month.Month && inv.Status != InvoiceStatus.Cancelled)
                .Sum(inv => inv.GrandTotal));
            monthlyCollected.Add(payments
                .Where(p => p.Status == PaymentStatus.Completed && p.PaymentDate.Year == month.Year && p.PaymentDate.Month == month.Month)
                .Sum(p => p.Amount));
        }

        var topCustomers = invoices.Items
            .Where(i => i.Status != InvoiceStatus.Cancelled)
            .GroupBy(i => i.CustomerName)
            .Select(g => new DashboardTopCustomerItem
            {
                CustomerName = g.Key,
                TotalBilled = g.Sum(x => x.GrandTotal),
                BalanceDue = g.Sum(x => x.BalanceDue)
            })
            .OrderByDescending(x => x.TotalBilled)
            .Take(5)
            .ToList();

        var vm = new DashboardViewModel
        {
            TotalCustomers = customers.TotalCount,
            TotalProducts = products.TotalCount,
            OpenInvoices = invoices.Items.Count(i => i.BalanceDue > 0),
            PaidInvoices = invoices.Items.Count(i => i.Status == InvoiceStatus.Paid),
            PendingInvoices = invoices.Items.Count(i => i.Status == InvoiceStatus.Issued),
            PartialInvoices = invoices.Items.Count(i => i.Status == InvoiceStatus.PartiallyPaid),
            DraftInvoices = invoices.Items.Count(i => i.Status == InvoiceStatus.Draft),
            CancelledInvoices = invoices.Items.Count(i => i.Status == InvoiceStatus.Cancelled),
            OverdueInvoices = invoices.Items.Count(i => i.Status == InvoiceStatus.Overdue),
            TotalRevenue = invoices.Items.Where(i => i.Status != InvoiceStatus.Cancelled).Sum(i => i.GrandTotal),
            TotalCollected = invoices.Items.Sum(i => i.AmountPaid),
            TotalOutstanding = invoices.Items.Sum(i => i.BalanceDue),
            TotalOverdueAmount = overdue.Sum(i => i.BalanceDue),
            TotalCgst = invoices.Items.Sum(i => i.TotalCgst),
            TotalSgst = invoices.Items.Sum(i => i.TotalSgst),
            TotalIgst = invoices.Items.Sum(i => i.TotalIgst),
            MonthlyLabels = labels,
            MonthlyRevenue = monthlyRevenue,
            MonthlyCollected = monthlyCollected,
            RecentInvoices = invoices.Items.Take(6).ToList(),
            RecentPayments = payments.Take(6).ToList(),
            TopCustomers = topCustomers,
            OverdueSummary = overdue.Take(5).ToList()
        };

        if (User.IsInRole(RoleNames.Accountant))
            return View("AnalystDashboard", vm);

        return View(vm);
    }

    [AllowAnonymous]
    public IActionResult Error() => View();
}
