using InvoicePro.Common.Constants;
using InvoicePro.Domain.Entities;
using InvoicePro.Domain.Interfaces;
using InvoicePro.Infrastructure.Identity;
using InvoicePro.Web.Constants;
using InvoicePro.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InvoicePro.Web.Controllers;

public sealed class AccountController(
    SignInManager<ApplicationUser> signInManager,
    UserManager<ApplicationUser> userManager,
    ICustomerRepository customerRepository,
    IUnitOfWork unitOfWork) : Controller
{
    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null) =>
        View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await userManager.FindByEmailAsync(model.Email);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        var result = await signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        var roles = await userManager.GetRolesAsync(user);
        var primaryRole = roles.FirstOrDefault() ?? string.Empty;
        HttpContext.Session.SetString(AppConstants.SessionUserRoleKey, primaryRole);

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        if (primaryRole == RoleNames.Customer)
            return RedirectToAction("Index", RouteNames.Portal);

        return RedirectToAction(nameof(HomeController.Index), RouteNames.Home);
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        var normalizedEmail = model.Email.Trim().ToLowerInvariant();
        if (await userManager.FindByEmailAsync(normalizedEmail) is not null)
        {
            ModelState.AddModelError(nameof(model.Email), ValidationMessages.EmailAlreadyInUse);
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = normalizedEmail,
            Email = normalizedEmail,
            FullName = model.FullName.Trim(),
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            foreach (var err in createResult.Errors)
                ModelState.AddModelError(string.Empty, err.Description);
            return View(model);
        }

        await userManager.AddToRoleAsync(user, RoleNames.Customer);

        if (!await customerRepository.EmailExistsAsync(normalizedEmail, null, cancellationToken))
        {
            await customerRepository.AddAsync(new Customer
            {
                Name = model.FullName.Trim(),
                Email = normalizedEmail,
                Phone = model.Phone.Trim(),
                StateCode = model.StateCode.Trim().ToUpperInvariant(),
                BillingAddress = model.BillingAddress.Trim(),
                ApplicationUserId = user.Id
            }, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        await signInManager.SignInAsync(user, isPersistent: false);
        HttpContext.Session.SetString(AppConstants.SessionUserRoleKey, RoleNames.Customer);

        return RedirectToAction("Index", RouteNames.Portal);
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet, AllowAnonymous]
    public IActionResult AccessDenied()
    {
        ViewBag.Message = UiText.MsgAccessDenied;
        return View();
    }
}
