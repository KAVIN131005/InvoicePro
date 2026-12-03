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

public sealed class InvoiceServiceTests
{
    private readonly Mock<IInvoiceRepository> _invoiceRepo = new();
    private readonly Mock<ICustomerRepository> _customerRepo = new();
    private readonly Mock<IProductRepository> _productRepo = new();
    private readonly Mock<IBusinessProfileRepository> _businessRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private InvoiceService CreateSut() =>
        new(_invoiceRepo.Object, _customerRepo.Object, _productRepo.Object, _businessRepo.Object, _uow.Object);

    [Fact]
    public async Task CreateAsync_IntraState_CalculatesCgstAndSgstAndSnapshotsProduct()
    {
        var customerId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        _businessRepo.Setup(r => r.GetPrimaryProfileAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BusinessProfile { StateCode = "29", InvoicePrefix = "INV" });
        _customerRepo.Setup(r => r.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Customer { Id = customerId, Name = "Acme", StateCode = "29" });
        _productRepo.Setup(r => r.GetWithTaxRatesAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Product
            {
                Id = productId,
                Name = "Cloud Consulting",
                HsnSacCode = "998314",
                UnitPrice = 1000m,
                ProductTaxRates = [new ProductTaxRate { TaxRate = new TaxRate { RatePercentage = 18m, IsActive = true } }]
            });
        _invoiceRepo.Setup(r => r.GenerateNextInvoiceNumberAsync("INV", It.IsAny<CancellationToken>()))
            .ReturnsAsync("INV-2026-0001");

        var sut = CreateSut();
        var result = await sut.CreateAsync(new CreateInvoiceRequest(
            customerId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(15), null,
            [new InvoiceLineRequest(productId, 2m)]));

        result.IsSuccess.Should().BeTrue();
        result.Value!.SubTotal.Should().Be(2000m);
        result.Value.TotalCgst.Should().Be(180m);
        result.Value.TotalSgst.Should().Be(180m);
        result.Value.TotalIgst.Should().Be(0m);
        result.Value.GrandTotal.Should().Be(2360m);
        result.Value.Lines[0].ProductName.Should().Be("Cloud Consulting");
        result.Value.Lines[0].UnitPrice.Should().Be(1000m);
    }

    [Fact]
    public async Task CreateAsync_InterState_CalculatesIgstOnly()
    {
        var customerId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        _businessRepo.Setup(r => r.GetPrimaryProfileAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BusinessProfile { StateCode = "29", InvoicePrefix = "INV" });
        _customerRepo.Setup(r => r.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Customer { Id = customerId, Name = "Mumbai Corp", StateCode = "27" });
        _productRepo.Setup(r => r.GetWithTaxRatesAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Product
            {
                Id = productId,
                Name = "License",
                HsnSacCode = "997331",
                UnitPrice = 500m,
                ProductTaxRates = [new ProductTaxRate { TaxRate = new TaxRate { RatePercentage = 18m, IsActive = true } }]
            });
        _invoiceRepo.Setup(r => r.GenerateNextInvoiceNumberAsync("INV", It.IsAny<CancellationToken>()))
            .ReturnsAsync("INV-2026-0002");

        var sut = CreateSut();
        var result = await sut.CreateAsync(new CreateInvoiceRequest(
            customerId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(30), null,
            [new InvoiceLineRequest(productId, 1m)]));

        result.IsSuccess.Should().BeTrue();
        result.Value!.TotalCgst.Should().Be(0m);
        result.Value.TotalSgst.Should().Be(0m);
        result.Value.TotalIgst.Should().Be(90m);
        result.Value.GrandTotal.Should().Be(590m);
    }

    [Fact]
    public async Task CreateAsync_RaisesInvoiceCreatedEvent()
    {
        var customerId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        _businessRepo.Setup(r => r.GetPrimaryProfileAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BusinessProfile { StateCode = "29", InvoicePrefix = "INV" });
        _customerRepo.Setup(r => r.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Customer { Id = customerId, Name = "Acme", StateCode = "29" });
        _productRepo.Setup(r => r.GetWithTaxRatesAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Product { Id = productId, Name = "Item", HsnSacCode = "1001", UnitPrice = 100m });
        _invoiceRepo.Setup(r => r.GenerateNextInvoiceNumberAsync("INV", It.IsAny<CancellationToken>()))
            .ReturnsAsync("INV-2026-0003");

        var sut = CreateSut();
        InvoiceCreatedEventArgs? captured = null;
        sut.InvoiceCreated += (_, args) => captured = args;

        await sut.CreateAsync(new CreateInvoiceRequest(
            customerId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(10), null,
            [new InvoiceLineRequest(productId, 1m)]));

        captured.Should().NotBeNull();
        captured!.InvoiceNumber.Should().Be("INV-2026-0003");
    }

    [Fact]
    public async Task CreateAsync_EmptyLines_ReturnsBusinessRuleFailure()
    {
        var sut = CreateSut();
        var result = await sut.CreateAsync(new CreateInvoiceRequest(
            Guid.NewGuid(), DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(10), null, []));

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BusinessRuleViolation);
    }

    [Fact]
    public async Task CreateAsync_MissingCustomer_ReturnsNotFound()
    {
        _customerRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        var sut = CreateSut();
        var result = await sut.CreateAsync(new CreateInvoiceRequest(
            Guid.NewGuid(), DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(10), null,
            [new InvoiceLineRequest(Guid.NewGuid(), 1m)]));

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NotFound);
    }
}
