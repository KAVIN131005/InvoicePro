using InvoicePro.Common.Constants;
using InvoicePro.Common.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentService.API.Data;

namespace PaymentService.API.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize(Roles = RoleNames.StaffRoles)]
public sealed class PaymentsController(PaymentDbContext db) : ControllerBase
{
    [HttpGet("invoice/{invoiceId:guid}")]
    public async Task<IActionResult> GetByInvoice(Guid invoiceId, CancellationToken cancellationToken) =>
        Ok(await db.Payments.Where(p => p.InvoiceId == invoiceId).AsNoTracking().ToListAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Record([FromBody] PaymentRecord request, CancellationToken cancellationToken)
    {
        if (request.Amount <= 0m)
            return BadRequest(new { error = ErrorCodes.PaymentMustBePositiveMessage });

        var existing = await db.Payments.AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdempotencyKey == request.IdempotencyKey, cancellationToken);
        if (existing is not null)
            return Ok(existing);

        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
        request.Amount = MoneyHelper.Round(request.Amount);
        request.PaymentNumber = $"PAY-{DateTime.UtcNow:yyyy}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";

        db.Payments.Add(request);
        await db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        return CreatedAtAction(nameof(GetByInvoice), new { invoiceId = request.InvoiceId }, request);
    }
}
