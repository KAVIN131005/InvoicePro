using InvoicePro.Application.DTOs;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
using InvoicePro.Domain.Enums;
using InvoicePro.Web.Constants;
using InvoicePro.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvoicePro.Web.Controllers;

[Authorize]
public sealed class InvoicesController(
    IInvoiceService invoiceService,
    IPaymentService paymentService,
    ICustomerService customerService,
    IProductService productService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, InvoiceStatus? status, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewBag.SearchTerm = q;
        ViewBag.Status = status;
        var result = await invoiceService.GetPagedAsync(q, status, null, page, AppConstants.DefaultPageSize, cancellationToken);
        return View(result);
    }

    [HttpGet, Authorize(Roles = RoleNames.StaffRoles)]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var customers = await customerService.GetPagedAsync(null, 1, AppConstants.MaxPageSize, cancellationToken);
        var products = await productService.GetPagedAsync(null, true, 1, AppConstants.MaxPageSize, cancellationToken);

        var vm = new InvoiceCreateViewModel
        {
            Customers = customers.Items,
            Products = products.Items
        };
        return View(vm);
    }

    [HttpPost, Authorize(Roles = RoleNames.StaffRoles), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InvoiceCreateViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.Customers = (await customerService.GetPagedAsync(null, 1, AppConstants.MaxPageSize, cancellationToken)).Items;
            model.Products = (await productService.GetPagedAsync(null, true, 1, AppConstants.MaxPageSize, cancellationToken)).Items;
            return View(model);
        }

        var lineRequests = model.Lines
            .Where(l => l.ProductId != Guid.Empty && l.Quantity > 0)
            .Select(l => new InvoiceLineRequest(l.ProductId, l.Quantity))
            .ToList();

        var res = await invoiceService.CreateAsync(
            new CreateInvoiceRequest(model.CustomerId, model.IssueDate, model.DueDate, model.Notes, lineRequests),
            cancellationToken);

        if (!res.IsSuccess || res.Value is null)
        {
            ModelState.AddModelError(string.Empty, res.ErrorMessage ?? "Failed to create invoice.");
            model.Customers = (await customerService.GetPagedAsync(null, 1, AppConstants.MaxPageSize, cancellationToken)).Items;
            model.Products = (await productService.GetPagedAsync(null, true, 1, AppConstants.MaxPageSize, cancellationToken)).Items;
            return View(model);
        }

        TempData["Success"] = UiText.MsgInvoiceCreated;
        return RedirectToAction(nameof(Details), new { id = res.Value.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        var res = await invoiceService.GetByIdAsync(id, cancellationToken);
        if (!res.IsSuccess || res.Value is null)
            return NotFound();

        if (User.IsInRole(RoleNames.Customer))
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            var customer = await customerService.GetByApplicationUserIdAsync(userId, cancellationToken);
            if (customer is null || res.Value.CustomerId != customer.Id)
                return Forbid();
        }

        return View(res.Value);
    }

    [HttpGet("invoices/by-number/{invoiceNumber:invoiceNo}")]
    public async Task<IActionResult> DetailsByNumber(string invoiceNumber, CancellationToken cancellationToken)
    {
        var paged = await invoiceService.GetPagedAsync(invoiceNumber, null, null, 1, 1, cancellationToken);
        var match = paged.Items.FirstOrDefault(i => i.InvoiceNumber.Equals(invoiceNumber, StringComparison.OrdinalIgnoreCase));
        if (match is null)
            return NotFound();

        return RedirectToAction(nameof(Details), new { id = match.Id });
    }

    [HttpPost, Authorize(Roles = RoleNames.StaffRoles), ValidateAntiForgeryToken]
    public async Task<IActionResult> RecordPayment(RecordPaymentViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Invalid payment details.";
            return RedirectToAction(nameof(Details), new { id = model.InvoiceId });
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

        return RedirectToAction(nameof(Details), new { id = model.InvoiceId });
    }
}
