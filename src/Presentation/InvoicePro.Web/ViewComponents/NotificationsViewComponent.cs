using System.Security.Claims;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
using InvoicePro.Domain.Entities;
using InvoicePro.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoicePro.Web.ViewComponents;

public sealed class NotificationsViewComponent(
    AppDbContext db,
    ICustomerService customerService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = HttpContext.User;
        if (user.Identity?.IsAuthenticated != true)
            return View(Array.Empty<Notification>());

        IReadOnlyList<Notification> items;
        if (user.IsInRole(RoleNames.Customer))
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var cust = await customerService.GetByApplicationUserIdAsync(userId);
            items = cust is null
                ? []
                : await db.Notifications
                    .Where(n => n.TargetRole == RoleNames.Customer && n.CustomerId == cust.Id)
                    .OrderByDescending(n => n.CreatedAtUtc)
                    .Take(8)
                    .AsNoTracking()
                    .ToListAsync();
        }
        else if (user.IsInRole(RoleNames.Accountant))
        {
            items = await db.Notifications
                .Where(n => n.TargetRole == RoleNames.Accountant || n.TargetRole == RoleNames.BusinessOwner)
                .OrderByDescending(n => n.CreatedAtUtc)
                .Take(8)
                .AsNoTracking()
                .ToListAsync();
        }
        else
        {
            items = await db.Notifications
                .Where(n => n.TargetRole == RoleNames.BusinessOwner)
                .OrderByDescending(n => n.CreatedAtUtc)
                .Take(8)
                .AsNoTracking()
                .ToListAsync();
        }

        return View(items);
    }
}
