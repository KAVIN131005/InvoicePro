using System.Text.Json;
using InvoicePro.Common.Constants;
using InvoicePro.Messaging.Abstractions;
using InvoicePro.Messaging.Events;
using InvoiceService.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

namespace InvoiceService.API.Controllers;

[ApiController]
[Route("api/products")]
[Authorize(Roles = RoleNames.AllRoles)]
public sealed class ProductsController(InvoiceDbContext db, IDistributedCache cache) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCatalogue(CancellationToken cancellationToken)
    {
        var cached = await cache.GetStringAsync(CacheKeys.ProductCatalogueAll, cancellationToken);
        if (!string.IsNullOrEmpty(cached))
            return Content(cached, "application/json");

        var items = await db.Products.Where(p => p.IsActive).AsNoTracking().OrderBy(p => p.Name).ToListAsync(cancellationToken);
        var json = JsonSerializer.Serialize(items);

        await cache.SetStringAsync(
            CacheKeys.ProductCatalogueAll,
            json,
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10) },
            cancellationToken);

        return Ok(items);
    }
}

[ApiController]
[Route("api/invoices")]
[Authorize(Roles = RoleNames.AllRoles)]
public sealed class InvoicesController(InvoiceDbContext db, IEventBus eventBus) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await db.Invoices.AsNoTracking().OrderByDescending(i => i.IssueDate).Take(50).ToListAsync(cancellationToken));

    [HttpGet("overdue")]
    [Authorize(Roles = RoleNames.StaffRoles)]
    public async Task<IActionResult> GetOverdue(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow.Date;
        var overdue = await db.Invoices
            .Where(i => i.DueDate < now && i.BalanceDue > 0m && i.Status != "Paid" && i.Status != "Cancelled")
            .AsNoTracking()
            .OrderBy(i => i.DueDate)
            .ToListAsync(cancellationToken);

        return Ok(overdue);
    }

    [HttpGet("top-debtors")]
    [Authorize(Roles = RoleNames.StaffRoles)]
    public async Task<IActionResult> GetTopDebtors([FromQuery] int limit = 10, CancellationToken cancellationToken = default)
    {
        var debtors = await db.Invoices
            .Where(i => i.BalanceDue > 0m && i.Status != "Paid" && i.Status != "Cancelled")
            .GroupBy(i => new { i.CustomerId, i.CustomerName, i.CustomerEmail })
            .Select(g => new
            {
                g.Key.CustomerId,
                g.Key.CustomerName,
                g.Key.CustomerEmail,
                OpenInvoices = g.Count(),
                TotalOutstanding = g.Sum(x => x.BalanceDue)
            })
            .OrderByDescending(x => x.TotalOutstanding)
            .Take(Math.Clamp(limit, 1, 50))
            .ToListAsync(cancellationToken);

        return Ok(debtors);
    }

    [HttpPost("publish-overdue")]
    [Authorize(Roles = RoleNames.StaffRoles)]
    public async Task<IActionResult> PublishOverdueEvents(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow.Date;
        var overdue = await db.Invoices
            .Where(i => i.DueDate < now && i.BalanceDue > 0m && i.Status != "Paid")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        foreach (var inv in overdue)
        {
            var evt = new InvoiceOverdueEvent(
                inv.Id, inv.InvoiceNumber, inv.CustomerId, inv.CustomerName,
                inv.CustomerEmail, inv.BalanceDue, inv.DueDate, DateTime.UtcNow);
            await eventBus.PublishAsync(evt, "invoice-overdue", cancellationToken);
        }

        return Ok(new { publishedCount = overdue.Count });
    }
}
