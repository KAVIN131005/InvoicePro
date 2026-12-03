using FluentAssertions;
using InvoicePro.Application.DTOs;
using InvoicePro.Application.Services;
using InvoicePro.Common.Constants;
using InvoicePro.Domain.Entities;
using InvoicePro.Domain.Enums;
using InvoicePro.Domain.Interfaces;
using Moq;
using Xunit;

namespace InvoicePro.Application.Tests;

public sealed class PaymentServiceTests
{
    private readonly Mock<IPaymentRepository> _paymentRepo = new();
    private readonly Mock<IInvoiceRepository> _invoiceRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private PaymentService CreateSut() =>
        new(_paymentRepo.Object, _invoiceRepo.Object, _uow.Object);

    [Fact]
    public async Task RecordPaymentAsync_PartialPayment_SetsPartiallyPaidAndUpdatesBalance()
    {
        var invoiceId = Guid.NewGuid();
        var invoice = new Invoice { Id = invoiceId, GrandTotal = 1000m, AmountPaid = 0m, BalanceDue = 1000m, Status = InvoiceStatus.Issued };

        _invoiceRepo.Setup(r => r.GetWithDetailsAsync(invoiceId, It.IsAny<CancellationToken>())).ReturnsAsync(invoice);
        _paymentRepo.Setup(r => r.GenerateNextPaymentNumberAsync(It.IsAny<CancellationToken>())).ReturnsAsync("PAY-2026-0001");

        var sut = CreateSut();
        var result = await sut.RecordPaymentAsync(new RecordPaymentRequest(
            invoiceId, 400m, PaymentMethod.Upi, DateTime.UtcNow, "UPI123", "idem-1", null));

        result.IsSuccess.Should().BeTrue();
        invoice.AmountPaid.Should().Be(400m);
        invoice.BalanceDue.Should().Be(600m);
        invoice.Status.Should().Be(InvoiceStatus.PartiallyPaid);
        _uow.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RecordPaymentAsync_FullPayment_SetsStatusPaid()
    {
        var invoiceId = Guid.NewGuid();
        var invoice = new Invoice { Id = invoiceId, GrandTotal = 1000m, AmountPaid = 400m, BalanceDue = 600m, Status = InvoiceStatus.PartiallyPaid };

        _invoiceRepo.Setup(r => r.GetWithDetailsAsync(invoiceId, It.IsAny<CancellationToken>())).ReturnsAsync(invoice);
        _paymentRepo.Setup(r => r.GenerateNextPaymentNumberAsync(It.IsAny<CancellationToken>())).ReturnsAsync("PAY-2026-0002");

        var sut = CreateSut();
        var result = await sut.RecordPaymentAsync(new RecordPaymentRequest(
            invoiceId, 600m, PaymentMethod.BankTransfer, DateTime.UtcNow, "NEFT99", "idem-2", null));

        result.IsSuccess.Should().BeTrue();
        invoice.BalanceDue.Should().Be(0m);
        invoice.Status.Should().Be(InvoiceStatus.Paid);
    }

    [Fact]
    public async Task RecordPaymentAsync_ExceedsBalance_ReturnsBusinessRuleFailure()
    {
        var invoiceId = Guid.NewGuid();
        var invoice = new Invoice { Id = invoiceId, GrandTotal = 500m, AmountPaid = 0m, BalanceDue = 500m, Status = InvoiceStatus.Issued };
        _invoiceRepo.Setup(r => r.GetWithDetailsAsync(invoiceId, It.IsAny<CancellationToken>())).ReturnsAsync(invoice);

        var sut = CreateSut();
        var result = await sut.RecordPaymentAsync(new RecordPaymentRequest(
            invoiceId, 600m, PaymentMethod.Cash, DateTime.UtcNow, null, "idem-3", null));

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BusinessRuleViolation);
        _paymentRepo.Verify(p => p.AddAsync(It.IsAny<Payment>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RecordPaymentAsync_DuplicateIdempotencyKey_ReturnsExistingPayment()
    {
        var invoiceId = Guid.NewGuid();
        var existing = new Payment { Id = Guid.NewGuid(), PaymentNumber = "PAY-2026-0001", InvoiceId = invoiceId, Amount = 250m, IdempotencyKey = "idem-dup" };
        _paymentRepo.Setup(r => r.GetByIdempotencyKeyAsync("idem-dup", It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var sut = CreateSut();
        var result = await sut.RecordPaymentAsync(new RecordPaymentRequest(
            invoiceId, 250m, PaymentMethod.Card, DateTime.UtcNow, null, "idem-dup", null));

        result.IsSuccess.Should().BeTrue();
        result.Value!.PaymentNumber.Should().Be("PAY-2026-0001");
        _paymentRepo.Verify(p => p.AddAsync(It.IsAny<Payment>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RecordPaymentAsync_ZeroOrNegativeAmount_ReturnsFailure()
    {
        var sut = CreateSut();
        var result = await sut.RecordPaymentAsync(new RecordPaymentRequest(
            Guid.NewGuid(), 0m, PaymentMethod.Cash, DateTime.UtcNow, null, "idem-zero", null));

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BusinessRuleViolation);
    }
}
