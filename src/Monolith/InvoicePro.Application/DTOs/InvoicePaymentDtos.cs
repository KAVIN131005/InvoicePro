using InvoicePro.Domain.Enums;

namespace InvoicePro.Application.DTOs;

public sealed record InvoiceLineRequest(Guid ProductId, decimal Quantity);

public sealed record CreateInvoiceRequest(
    Guid CustomerId,
    DateTime IssueDate,
    DateTime DueDate,
    string? Notes,
    IReadOnlyList<InvoiceLineRequest> Lines);

public sealed record InvoiceLineDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    string HsnSacCode,
    decimal UnitPrice,
    decimal Quantity,
    decimal TaxableAmount,
    decimal CgstRate,
    decimal CgstAmount,
    decimal SgstRate,
    decimal SgstAmount,
    decimal IgstRate,
    decimal IgstAmount,
    decimal LineTotal);

public sealed record InvoiceDto(
    Guid Id,
    string InvoiceNumber,
    Guid CustomerId,
    string CustomerName,
    string CustomerStateCode,
    DateTime IssueDate,
    DateTime DueDate,
    InvoiceStatus Status,
    decimal SubTotal,
    decimal TotalCgst,
    decimal TotalSgst,
    decimal TotalIgst,
    decimal TotalTax,
    decimal GrandTotal,
    decimal AmountPaid,
    decimal BalanceDue,
    string? Notes,
    IReadOnlyList<InvoiceLineDto> Lines,
    IReadOnlyList<PaymentDto> Payments);

public sealed record RecordPaymentRequest(
    Guid InvoiceId,
    decimal Amount,
    PaymentMethod PaymentMethod,
    DateTime PaymentDate,
    string? ReferenceNumber,
    string IdempotencyKey,
    string? Notes);

public sealed record PaymentDto(
    Guid Id,
    string PaymentNumber,
    Guid InvoiceId,
    DateTime PaymentDate,
    decimal Amount,
    PaymentMethod PaymentMethod,
    string? ReferenceNumber,
    string? Notes,
    string? InvoiceNumber = null,
    string? CustomerName = null,
    PaymentStatus Status = PaymentStatus.Completed);
