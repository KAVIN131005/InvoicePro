using InvoicePro.Application.DTOs;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
using InvoicePro.Web.Constants;
using InvoicePro.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvoicePro.Web.Controllers;

[Authorize(Roles = RoleNames.StaffRoles)]
public sealed class ProductsController(
    IProductService productService,
    ITaxRateService taxRateService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewBag.SearchTerm = q;
        var result = await productService.GetPagedAsync(q, false, page, AppConstants.DefaultPageSize, cancellationToken);
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? q, CancellationToken cancellationToken = default)
    {
        var result = await productService.GetPagedAsync(q, true, 1, AppConstants.DefaultPageSize, cancellationToken);
        return Json(result.Items);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var vm = new ProductFormViewModel
        {
            AvailableTaxRates = await taxRateService.GetAllActiveAsync(cancellationToken)
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableTaxRates = await taxRateService.GetAllActiveAsync(cancellationToken);
            return View(model);
        }

        var res = await productService.CreateAsync(
            new CreateProductRequest(model.Sku, model.Name, model.Description, model.HsnSacCode, model.UnitPrice, model.IsActive, model.SelectedTaxRateIds),
            cancellationToken);

        if (!res.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, res.ErrorMessage ?? "Failed to create product.");
            model.AvailableTaxRates = await taxRateService.GetAllActiveAsync(cancellationToken);
            return View(model);
        }

        TempData["Success"] = UiText.MsgProductCreated;
        return RedirectToAction(nameof(Index));
    }
}

[Authorize(Roles = RoleNames.StaffRoles)]
public sealed class TaxRatesController(ITaxRateService taxRateService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var rates = await taxRateService.GetAllActiveAsync(cancellationToken);
        return View(rates);
    }

    [HttpGet]
    public IActionResult Create() => View(new TaxRateFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaxRateFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        await taxRateService.CreateAsync(new CreateTaxRateRequest(model.Name, model.RatePercentage, model.IsActive), cancellationToken);
        TempData["Success"] = UiText.MsgTaxRateCreated;
        return RedirectToAction(nameof(Index));
    }
}
