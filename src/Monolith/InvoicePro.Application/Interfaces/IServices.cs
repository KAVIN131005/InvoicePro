using InvoicePro.Application.DTOs;
using InvoicePro.Common.Models;
using InvoicePro.Domain.Enums;

namespace InvoicePro.Application.Interfaces;

public interface ICustomerService
{
    Task<PagedResult<CustomerDto>> GetPagedAsync(string? searchTerm, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Result<CustomerDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CustomerDto?> GetByApplicationUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<Result<CustomerDto>> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default);
    Task<Result<CustomerDto>> UpdateAsync(UpdateCustomerRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> IsEmailUniqueAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

public interface ITaxRateService
{
    Task<IReadOnlyList<TaxRateDto>> GetAllActiveAsync(CancellationToken cancellationToken = default);
    Task<Result<TaxRateDto>> CreateAsync(CreateTaxRateRequest request, CancellationToken cancellationToken = default);
}

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetPagedAsync(string? searchTerm, bool activeOnly, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Result<ProductDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ProductDto>> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
    Task<Result<ProductDto>> UpdateAsync(UpdateProductRequest request, CancellationToken cancellationToken = default);
}

public interface IInvoiceService
{
    Task<PagedResult<InvoiceDto>> GetPagedAsync(string? searchTerm, InvoiceStatus? status, Guid? customerId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Result<InvoiceDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<InvoiceDto>> CreateAsync(CreateInvoiceRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InvoiceDto>> GetOverdueAsync(CancellationToken cancellationToken = default);
}

public interface IPaymentService
{
    Task<Result<PaymentDto>> RecordPaymentAsync(RecordPaymentRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PaymentDto>> GetByInvoiceIdAsync(Guid invoiceId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PaymentDto>> GetRecentAsync(int take = 100, CancellationToken cancellationToken = default);
}

public interface IReportRepository
{
    Task<IReadOnlyList<ReceivablesAgeingDto>> GetReceivablesAgeingAsync(CancellationToken cancellationToken = default);
    Task<CustomerLedgerSummaryDto?> GetCustomerLedgerSummaryAsync(Guid customerId, CancellationToken cancellationToken = default);
}

public interface IReportService
{
    Task<IReadOnlyList<ReceivablesAgeingDto>> GetReceivablesAgeingAsync(CancellationToken cancellationToken = default);
    Task<CustomerLedgerSummaryDto?> GetCustomerLedgerSummaryAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<byte[]> ExportLedgerCsvAsync(CancellationToken cancellationToken = default);
}
