using InvoicePro.Common.Constants;
using InvoicePro.Domain.Interfaces;
using InvoicePro.Infrastructure.Identity;
using InvoicePro.Web.Constants;
using InvoicePro.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InvoicePro.Web.Controllers;

[Authorize(Roles = RoleNames.BusinessOwner)]
public sealed class SettingsController(
    IBusinessProfileRepository businessProfileRepository,
    IUnitOfWork unitOfWork,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var profile = await businessProfileRepository.GetPrimaryProfileAsync(cancellationToken);
        var accountants = await userManager.GetUsersInRoleAsync(RoleNames.Accountant);

        var vm = new SettingsViewModel
        {
            Id = profile?.Id ?? Guid.Empty,
            BusinessName = profile?.BusinessName ?? string.Empty,
            Gstin = profile?.Gstin ?? string.Empty,
            StateCode = profile?.StateCode ?? string.Empty,
            Address = profile?.Address ?? string.Empty,
            Email = profile?.Email ?? string.Empty,
            Phone = profile?.Phone ?? string.Empty,
            InvoicePrefix = profile?.InvoicePrefix ?? "INV",
            Accountants = accountants.Select(a => $"{a.FullName} ({a.Email})").ToList()
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(SettingsViewModel model, CancellationToken cancellationToken)
    {
        var profile = await businessProfileRepository.GetByIdAsync(model.Id, cancellationToken);
        if (profile is not null)
        {
            profile.BusinessName = model.BusinessName.Trim();
            profile.Gstin = model.Gstin.Trim().ToUpperInvariant();
            profile.StateCode = model.StateCode.Trim().ToUpperInvariant();
            profile.Address = model.Address.Trim();
            profile.Email = model.Email.Trim();
            profile.Phone = model.Phone.Trim();
            profile.InvoicePrefix = model.InvoicePrefix.Trim().ToUpperInvariant();
            profile.UpdatedAtUtc = DateTime.UtcNow;

            businessProfileRepository.Update(profile);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            TempData["Success"] = UiText.MsgSettingsUpdated;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAccountant(string fullName, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            TempData["Error"] = "Email and password are required to create an Accountant.";
            return RedirectToAction(nameof(Index));
        }

        var user = new ApplicationUser
        {
            UserName = email.Trim().ToLowerInvariant(),
            Email = email.Trim().ToLowerInvariant(),
            FullName = fullName.Trim(),
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(Index));
        }

        await userManager.AddToRoleAsync(user, RoleNames.Accountant);
        TempData["Success"] = UiText.MsgAccountantCreated;
        return RedirectToAction(nameof(Index));
    }
}
