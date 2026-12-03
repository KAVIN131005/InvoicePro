using InvoicePro.Application.DTOs;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
using InvoicePro.Common.Helpers;
using InvoicePro.Common.Models;
using InvoicePro.Domain.Entities;
using InvoicePro.Domain.Enums;
using InvoicePro.Domain.Interfaces;

namespace InvoicePro.Application.Services;

public sealed class PaymentService(
    IPaymentRepository paymentRepository,
    IInvoiceRepository invoiceRepository,
    IUnitOfWork unitOfWork) : IPaymentService
{
    public async Task<Result<PaymentDto>> RecordPaymentAsync(RecordPaymentRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0m)
            return Result<PaymentDto>.Failure(ErrorCodes.BusinessRuleViolation, ErrorCodes.PaymentMustBePositiveMessage);

        var existingByKey = await paymentRepository.GetByIdempotencyKeyAsync(request.IdempotencyKey, cancellationToken);
        if (existingByKey is not null)
            return Result<PaymentDto>.Success(MapToDto(existingByKey));

        var invoice = await invoiceRepository.GetWithDetailsAsync(request.InvoiceId, cancellationToken);
        if (invoice is null)
            return Result<PaymentDto>.Failure(ErrorCodes.NotFound, ErrorCodes.InvoiceNotFoundMessage);

        if (invoice.Status is InvoiceStatus.Paid or InvoiceStatus.Cancelled)
            return Result<PaymentDto>.Failure(ErrorCodes.BusinessRuleViolation, ErrorCodes.InvoiceAlreadyPaidMessage);

        var roundedAmount = MoneyHelper.Round(request.Amount);
        if (roundedAmount > invoice.BalanceDue)
            return Result<PaymentDto>.Failure(ErrorCodes.BusinessRuleViolation, ErrorCodes.PaymentExceedsBalanceMessage);

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var paymentNumber = await paymentRepository.GenerateNextPaymentNumberAsync(cancellationToken);
            var payment = new Payment
            {
                PaymentNumber = paymentNumber,
                InvoiceId = invoice.Id,
                PaymentDate = request.PaymentDate,
                Amount = roundedAmount,
                PaymentMethod = request.PaymentMethod,
                ReferenceNumber = request.ReferenceNumber?.Trim(),
                IdempotencyKey = string.IsNullOrWhiteSpace(request.IdempotencyKey)
                    ? Guid.NewGuid().ToString("N")
                    : request.IdempotencyKey.Trim(),
                Notes = request.Notes?.Trim()
            };

            invoice.AmountPaid = MoneyHelper.Round(invoice.AmountPaid + roundedAmount);
            invoice.BalanceDue = MoneyHelper.Round(invoice.GrandTotal - invoice.AmountPaid);
            invoice.Status = invoice.BalanceDue <= 0m
                ? InvoiceStatus.Paid
                : InvoiceStatus.PartiallyPaid;
            invoice.UpdatedAtUtc = DateTime.UtcNow;

            await paymentRepository.AddAsync(payment, cancellationToken);
            invoiceRepository.Update(invoice);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result<PaymentDto>.Success(MapToDto(payment));
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<IReadOnlyList<PaymentDto>> GetByInvoiceIdAsync(Guid invoiceId, CancellationToken cancellationToken = default)
    {
        var payments = await paymentRepository.GetByInvoiceIdAsync(invoiceId, cancellationToken);
        return payments.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<PaymentDto>> GetRecentAsync(int take = 100, CancellationToken cancellationToken = default)
    {
        var payments = await paymentRepository.GetRecentWithInvoiceAsync(take, cancellationToken);
        return payments.Select(MapToDto).ToList();
    }

    private static PaymentDto MapToDto(Payment p) =>
        new(p.Id, p.PaymentNumber, p.InvoiceId, p.PaymentDate, p.Amount, p.PaymentMethod, p.ReferenceNumber, p.Notes, p.Invoice?.InvoiceNumber, p.Invoice?.Customer?.Name, p.Status);
}
