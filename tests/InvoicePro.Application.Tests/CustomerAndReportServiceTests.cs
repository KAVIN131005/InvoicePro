using System.Text;
using FluentAssertions;
using InvoicePro.Application.DTOs;
using InvoicePro.Application.Interfaces;
using InvoicePro.Application.Services;
using InvoicePro.Common.Constants;
using InvoicePro.Common.Models;
using InvoicePro.Domain.Entities;
using InvoicePro.Domain.Enums;
using InvoicePro.Domain.Interfaces;
using Moq;
using Xunit;

namespace InvoicePro.Application.Tests;

public sealed class CustomerAndReportServiceTests
{
    [Fact]
    public async Task CustomerCreateAsync_DuplicateEmail_ReturnsDuplicateFailure()
    {
        var customerRepo = new Mock<ICustomerRepository>();
        var uow = new Mock<IUnitOfWork>();
        customerRepo.Setup(r => r.EmailExistsAsync("dup@test.com", null, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var sut = new CustomerService(customerRepo.Object, uow.Object);
        var result = await sut.CreateAsync(new CreateCustomerRequest("Test", "dup@test.com", "9999999999", null, "29", "Addr", 10000m));

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.DuplicateResource);
    }

    [Fact]
    public async Task ExportLedgerCsvAsync_GeneratesValidCsvWithHeaderAndEscapedCustomerName()
    {
        var reportRepo = new Mock<IReportRepository>();
        var invoiceRepo = new Mock<IInvoiceRepository>();
        invoiceRepo.Setup(r => r.SearchPagedAsync(null, null, null, 1, AppConstants.MaxPageSize, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<Invoice>
            {
                Items =
                [
                    new Invoice
                    {
                        InvoiceNumber = "INV-2026-0001",
                        Customer = new Customer { Name = "Acme, Inc." },
                        IssueDate = new DateTime(2026, 10, 1),
                        DueDate = new DateTime(2026, 10, 31),
                        Status = InvoiceStatus.Issued,
                        SubTotal = 100m,
                        TotalTax = 18m,
                        GrandTotal = 118m,
                        AmountPaid = 0m,
                        BalanceDue = 118m
                    }
                ],
                TotalCount = 1
            });

        var sut = new ReportService(reportRepo.Object, invoiceRepo.Object);
        var bytes = await sut.ExportLedgerCsvAsync();
        var csv = Encoding.UTF8.GetString(bytes);

        csv.Should().Contain("InvoiceNumber,CustomerName,IssueDate,DueDate,Status,SubTotal,TotalTax,GrandTotal,AmountPaid,BalanceDue");
        csv.Should().Contain("INV-2026-0001,\"Acme, Inc.\",2026-10-01,2026-10-31,Issued,100.00,18.00,118.00,0.00,118.00");
    }
}
