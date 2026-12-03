using InvoicePro.Application.DTOs;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
using InvoicePro.Web.Constants;
using InvoicePro.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvoicePro.Web.Controllers;

[Authorize(Roles = RoleNames.StaffRoles)]
public sealed class CustomersController(ICustomerService customerService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewBag.SearchTerm = q;
        var result = await customerService.GetPagedAsync(q, page, AppConstants.DefaultPageSize, cancellationToken);
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? q, CancellationToken cancellationToken = default)
    {
        var result = await customerService.GetPagedAsync(q, 1, AppConstants.DefaultPageSize, cancellationToken);
        return Json(result.Items);
    }

    [AcceptVerbs("GET", "POST")]
    public async Task<IActionResult> CheckEmail(string email, Guid? id, CancellationToken cancellationToken = default)
    {
        var isUnique = await customerService.IsEmailUniqueAsync(email, id, cancellationToken);
        return Json(isUnique ? true : ValidationMessages.EmailAlreadyInUse);
    }

    [HttpGet]
    public IActionResult Create() => View(new CustomerFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CustomerFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        var res = await customerService.CreateAsync(
            new CreateCustomerRequest(model.Name, model.Email, model.Phone, model.Gstin, model.StateCode, model.BillingAddress, model.CreditLimit),
            cancellationToken);

        if (!res.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, res.ErrorMessage ?? "Failed to create customer.");
            return View(model);
        }

        TempData["Success"] = UiText.MsgCustomerCreated;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
        var res = await customerService.GetByIdAsync(id, cancellationToken);
        if (!res.IsSuccess || res.Value is null)
            return NotFound();

        var c = res.Value;
        return View(new CustomerFormViewModel
        {
            Id = c.Id,
            Name = c.Name,
            Email = c.Email,
            Phone = c.Phone,
            Gstin = c.Gstin,
            StateCode = c.StateCode,
            BillingAddress = c.BillingAddress,
            CreditLimit = c.CreditLimit
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CustomerFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || !model.Id.HasValue)
            return View(model);

        var res = await customerService.UpdateAsync(
            new UpdateCustomerRequest(model.Id.Value, model.Name, model.Email, model.Phone, model.Gstin, model.StateCode, model.BillingAddress, model.CreditLimit),
            cancellationToken);

        if (!res.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, res.ErrorMessage ?? "Failed to update customer.");
            return View(model);
        }

        TempData["Success"] = UiText.MsgCustomerUpdated;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, Authorize(Roles = RoleNames.BusinessOwner), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var res = await customerService.DeleteAsync(id, cancellationToken);
        if (!res.IsSuccess)
            TempData["Error"] = res.ErrorMessage;
        else
            TempData["Success"] = UiText.MsgCustomerDeleted;

        return RedirectToAction(nameof(Index));
    }
}
