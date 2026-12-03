using InvoicePro.Application.DTOs;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
using InvoicePro.Common.Models;
using InvoicePro.Domain.Entities;
using InvoicePro.Domain.Interfaces;

namespace InvoicePro.Application.Services;

public sealed class CustomerService(
    ICustomerRepository customerRepository,
    IUnitOfWork unitOfWork) : ICustomerService
{
    public async Task<PagedResult<CustomerDto>> GetPagedAsync(string? searchTerm, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var paged = await customerRepository.SearchPagedAsync(searchTerm, pageNumber, pageSize, cancellationToken);
        return new PagedResult<CustomerDto>
        {
            Items = paged.Items.Select(MapToDto).ToList(),
            TotalCount = paged.TotalCount,
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize
        };
    }

    public async Task<Result<CustomerDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByIdAsync(id, cancellationToken);
        return customer is null
            ? Result<CustomerDto>.Failure(ErrorCodes.NotFound, ErrorCodes.CustomerNotFoundMessage)
            : Result<CustomerDto>.Success(MapToDto(customer));
    }

    public async Task<CustomerDto?> GetByApplicationUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByApplicationUserIdAsync(userId, cancellationToken);
        return customer is null ? null : MapToDto(customer);
    }

    public async Task<Result<CustomerDto>> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        if (await customerRepository.EmailExistsAsync(request.Email, null, cancellationToken))
            return Result<CustomerDto>.Failure(ErrorCodes.DuplicateResource, ErrorCodes.DuplicateEmailMessage);

        var entity = new Customer
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Phone = request.Phone.Trim(),
            Gstin = string.IsNullOrWhiteSpace(request.Gstin) ? null : request.Gstin.Trim().ToUpperInvariant(),
            StateCode = request.StateCode.Trim().ToUpperInvariant(),
            BillingAddress = request.BillingAddress.Trim(),
            CreditLimit = request.CreditLimit
        };

        await customerRepository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CustomerDto>.Success(MapToDto(entity));
    }

    public async Task<Result<CustomerDto>> UpdateAsync(UpdateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await customerRepository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return Result<CustomerDto>.Failure(ErrorCodes.NotFound, ErrorCodes.CustomerNotFoundMessage);

        if (await customerRepository.EmailExistsAsync(request.Email, request.Id, cancellationToken))
            return Result<CustomerDto>.Failure(ErrorCodes.DuplicateResource, ErrorCodes.DuplicateEmailMessage);

        entity.Name = request.Name.Trim();
        entity.Email = request.Email.Trim().ToLowerInvariant();
        entity.Phone = request.Phone.Trim();
        entity.Gstin = string.IsNullOrWhiteSpace(request.Gstin) ? null : request.Gstin.Trim().ToUpperInvariant();
        entity.StateCode = request.StateCode.Trim().ToUpperInvariant();
        entity.BillingAddress = request.BillingAddress.Trim();
        entity.CreditLimit = request.CreditLimit;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        customerRepository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CustomerDto>.Success(MapToDto(entity));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await customerRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
            return Result.Failure(ErrorCodes.NotFound, ErrorCodes.CustomerNotFoundMessage);

        customerRepository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public Task<bool> IsEmailUniqueAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default) =>
        customerRepository.EmailExistsAsync(email, excludeId, cancellationToken)
            .ContinueWith(t => !t.Result, cancellationToken);

    private static CustomerDto MapToDto(Customer c) =>
        new(c.Id, c.Name, c.Email, c.Phone, c.Gstin, c.StateCode, c.BillingAddress, c.CreditLimit, c.CreatedAtUtc);
}
