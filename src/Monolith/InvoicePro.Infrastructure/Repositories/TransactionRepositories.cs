using InvoicePro.Application.DTOs;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Models;
using InvoicePro.Domain.Entities;
using InvoicePro.Domain.Enums;
using InvoicePro.Domain.Interfaces;
using InvoicePro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InvoicePro.Infrastructure.Repositories;

public sealed class InvoiceRepository(AppDbContext context)
    : Repository<Invoice>(context), IInvoiceRepository
{
    public Task<Invoice?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default) =>
        DbSet.Include(i => i.Customer)
            .Include(i => i.Lines)
            .Include(i => i.Payments)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

    public async Task<PagedResult<Invoice>> SearchPagedAsync(
        string? searchTerm,
        InvoiceStatus? status,
        Guid? customerId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet.Include(i => i.Customer).AsNoTracking();

        if (status.HasValue)
            query = query.Where(i => i.Status == status.Value);

        if (customerId.HasValue)
            query = query.Where(i => i.CustomerId == customerId.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(i => i.InvoiceNumber.Contains(term) || i.Customer.Name.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(i => i.IssueDate)
            .ThenByDescending(i => i.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Invoice> { Items = items, TotalCount = total, PageNumber = pageNumber, PageSize = pageSize };
    }

    public async Task<IReadOnlyList<Invoice>> GetOverdueInvoicesAsync(DateTime asOfDateUtc, CancellationToken cancellationToken = default) =>
        await DbSet.Include(i => i.Customer)
            .Where(i => i.DueDate < asOfDateUtc && i.BalanceDue > 0m && i.Status != InvoiceStatus.Cancelled && i.Status != InvoiceStatus.Paid)
            .AsNoTracking()
            .OrderBy(i => i.DueDate)
            .ToListAsync(cancellationToken);

    public async Task<string> GenerateNextInvoiceNumberAsync(string prefix, CancellationToken cancellationToken = default)
    {
        var count = await DbSet.CountAsync(cancellationToken);
        return $"{prefix}-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";
    }
}

public sealed class PaymentRepository(AppDbContext context)
    : Repository<Payment>(context), IPaymentRepository
{
    public Task<Payment?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default) =>
        DbSet.AsNoTracking().FirstOrDefaultAsync(p => p.IdempotencyKey == idempotencyKey, cancellationToken);

    public async Task<IReadOnlyList<Payment>> GetByInvoiceIdAsync(Guid invoiceId, CancellationToken cancellationToken = default) =>
        await DbSet.Where(p => p.InvoiceId == invoiceId).AsNoTracking().OrderByDescending(p => p.PaymentDate).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Payment>> GetRecentWithInvoiceAsync(int take = 100, CancellationToken cancellationToken = default) =>
        await DbSet.Include(p => p.Invoice).ThenInclude(i => i.Customer)
            .AsNoTracking()
            .OrderByDescending(p => p.PaymentDate)
            .ThenByDescending(p => p.CreatedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<string> GenerateNextPaymentNumberAsync(CancellationToken cancellationToken = default)
    {
        var count = await DbSet.CountAsync(cancellationToken);
        return $"PAY-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";
    }
}

public sealed class ReportRepository(AppDbContext context) : IReportRepository
{
    public async Task<IReadOnlyList<ReceivablesAgeingDto>> GetReceivablesAgeingAsync(CancellationToken cancellationToken = default) =>
        await context.Set<ReceivablesAgeingDto>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<CustomerLedgerSummaryDto?> GetCustomerLedgerSummaryAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var results = await context.Set<CustomerLedgerSummaryDto>()
            .FromSqlInterpolated($"EXEC sp_GetCustomerLedgerSummary @CustomerId = {customerId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return results.FirstOrDefault();
    }
}
