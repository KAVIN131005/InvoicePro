using InvoicePro.Application.DTOs;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
using InvoicePro.Common.Helpers;
using InvoicePro.Common.Models;
using InvoicePro.Domain.Entities;
using InvoicePro.Domain.Enums;
using InvoicePro.Domain.Interfaces;

namespace InvoicePro.Application.Services;

public sealed class InvoiceCreatedEventArgs(Guid invoiceId, string invoiceNumber, decimal grandTotal) : EventArgs
{
    public Guid InvoiceId { get; } = invoiceId;
    public string InvoiceNumber { get; } = invoiceNumber;
    public decimal GrandTotal { get; } = grandTotal;
}

public sealed class InvoiceService(
    IInvoiceRepository invoiceRepository,
    ICustomerRepository customerRepository,
    IProductRepository productRepository,
    IBusinessProfileRepository businessProfileRepository,
    IUnitOfWork unitOfWork) : IInvoiceService
{
    /// <summary>
    /// Domain/Application event raised when a new invoice is created.
    /// </summary>
    public event EventHandler<InvoiceCreatedEventArgs>? InvoiceCreated;

    public async Task<PagedResult<InvoiceDto>> GetPagedAsync(
        string? searchTerm,
        InvoiceStatus? status,
        Guid? customerId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var paged = await invoiceRepository.SearchPagedAsync(searchTerm, status, customerId, pageNumber, pageSize, cancellationToken);
        return new PagedResult<InvoiceDto>
        {
            Items = paged.Items.Select(MapToDto).ToList(),
            TotalCount = paged.TotalCount,
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize
        };
    }

    public async Task<Result<InvoiceDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var invoice = await invoiceRepository.GetWithDetailsAsync(id, cancellationToken);
        return invoice is null
            ? Result<InvoiceDto>.Failure(ErrorCodes.NotFound, ErrorCodes.InvoiceNotFoundMessage)
            : Result<InvoiceDto>.Success(MapToDto(invoice));
    }

    public async Task<Result<InvoiceDto>> CreateAsync(CreateInvoiceRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Lines is null || request.Lines.Count == 0)
            return Result<InvoiceDto>.Failure(ErrorCodes.BusinessRuleViolation, ErrorCodes.InvoiceMustHaveLinesMessage);

        var customer = await customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer is null)
            return Result<InvoiceDto>.Failure(ErrorCodes.NotFound, ErrorCodes.CustomerNotFoundMessage);

        var businessProfile = await businessProfileRepository.GetPrimaryProfileAsync(cancellationToken);
        var businessStateCode = businessProfile?.StateCode ?? customer.StateCode;
        var prefix = businessProfile?.InvoicePrefix ?? "INV";

        var invoiceNumber = await invoiceRepository.GenerateNextInvoiceNumberAsync(prefix, cancellationToken);
        var invoice = new Invoice
        {
            InvoiceNumber = invoiceNumber,
            CustomerId = customer.Id,
            Customer = customer,
            IssueDate = request.IssueDate.Date,
            DueDate = request.DueDate.Date,
            Status = InvoiceStatus.Issued,
            Notes = request.Notes?.Trim()
        };

        foreach (var lineReq in request.Lines)
        {
            var product = await productRepository.GetWithTaxRatesAsync(lineReq.ProductId, cancellationToken);
            if (product is null)
                return Result<InvoiceDto>.Failure(ErrorCodes.NotFound, ErrorCodes.ProductNotFoundMessage);

            var totalGstRate = product.ProductTaxRates
                .Where(pt => pt.TaxRate is not null && pt.TaxRate.IsActive)
                .Sum(pt => pt.TaxRate.RatePercentage);

            var gst = GstCalculator.CalculateLineTax(
                product.UnitPrice,
                lineReq.Quantity,
                totalGstRate,
                businessStateCode,
                customer.StateCode);

            var line = new InvoiceLine
            {
                ProductId = product.Id,
                ProductNameSnapshot = product.Name,
                HsnSacSnapshot = product.HsnSacCode,
                UnitPriceSnapshot = product.UnitPrice,
                CgstRateSnapshot = gst.CgstRate,
                SgstRateSnapshot = gst.SgstRate,
                IgstRateSnapshot = gst.IgstRate,
                Quantity = lineReq.Quantity,
                TaxableAmount = gst.TaxableAmount,
                CgstAmount = gst.CgstAmount,
                SgstAmount = gst.SgstAmount,
                IgstAmount = gst.IgstAmount,
                LineTotal = gst.LineTotal
            };

            invoice.Lines.Add(line);
        }

        invoice.SubTotal = MoneyHelper.Round(invoice.Lines.Sum(l => l.TaxableAmount));
        invoice.TotalCgst = MoneyHelper.Round(invoice.Lines.Sum(l => l.CgstAmount));
        invoice.TotalSgst = MoneyHelper.Round(invoice.Lines.Sum(l => l.SgstAmount));
        invoice.TotalIgst = MoneyHelper.Round(invoice.Lines.Sum(l => l.IgstAmount));
        invoice.TotalTax = MoneyHelper.Round(invoice.TotalCgst + invoice.TotalSgst + invoice.TotalIgst);
        invoice.GrandTotal = MoneyHelper.Round(invoice.SubTotal + invoice.TotalTax);
        invoice.AmountPaid = 0m;
        invoice.BalanceDue = invoice.GrandTotal;

        await invoiceRepository.AddAsync(invoice, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        InvoiceCreated?.Invoke(this, new InvoiceCreatedEventArgs(invoice.Id, invoice.InvoiceNumber, invoice.GrandTotal));

        return Result<InvoiceDto>.Success(MapToDto(invoice));
    }

    public async Task<IReadOnlyList<InvoiceDto>> GetOverdueAsync(CancellationToken cancellationToken = default)
    {
        var overdue = await invoiceRepository.GetOverdueInvoicesAsync(DateTime.UtcNow.Date, cancellationToken);
        return overdue.Select(MapToDto).ToList();
    }

    internal static InvoiceDto MapToDto(Invoice i) =>
        new(
            i.Id,
            i.InvoiceNumber,
            i.CustomerId,
            i.Customer?.Name ?? string.Empty,
            i.Customer?.StateCode ?? string.Empty,
            i.IssueDate,
            i.DueDate,
            i.Status,
            i.SubTotal,
            i.TotalCgst,
            i.TotalSgst,
            i.TotalIgst,
            i.TotalTax,
            i.GrandTotal,
            i.AmountPaid,
            i.BalanceDue,
            i.Notes,
            i.Lines.Select(l => new InvoiceLineDto(
                l.Id,
                l.ProductId,
                l.ProductNameSnapshot,
                l.HsnSacSnapshot,
                l.UnitPriceSnapshot,
                l.Quantity,
                l.TaxableAmount,
                l.CgstRateSnapshot,
                l.CgstAmount,
                l.SgstRateSnapshot,
                l.SgstAmount,
                l.IgstRateSnapshot,
                l.IgstAmount,
                l.LineTotal)).ToList(),
            i.Payments.Select(p => new PaymentDto(
                p.Id,
                p.PaymentNumber,
                p.InvoiceId,
                p.PaymentDate,
                p.Amount,
                p.PaymentMethod,
                p.ReferenceNumber,
                p.Notes)).ToList());
}
