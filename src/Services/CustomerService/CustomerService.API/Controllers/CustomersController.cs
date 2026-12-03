using CustomerService.API.Data;
using InvoicePro.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CustomerService.API.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize(Roles = RoleNames.StaffRoles)]
public sealed class CustomersController(CustomerDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? q, CancellationToken cancellationToken)
    {
        var query = db.Customers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(c => c.Name.Contains(q) || c.Email.Contains(q));

        return Ok(await query.OrderBy(c => c.Name).Take(50).ToListAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var customer = await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CustomerRecord model, CancellationToken cancellationToken)
    {
        if (await db.Customers.AnyAsync(c => c.Email == model.Email, cancellationToken))
            return Conflict(new { error = ErrorCodes.DuplicateEmailMessage });

        db.Customers.Add(model);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
    }
}
