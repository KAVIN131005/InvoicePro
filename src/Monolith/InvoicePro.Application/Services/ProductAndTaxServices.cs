using InvoicePro.Application.DTOs;
using InvoicePro.Application.Interfaces;
using InvoicePro.Common.Constants;
using InvoicePro.Common.Models;
using InvoicePro.Domain.Entities;
using InvoicePro.Domain.Interfaces;

namespace InvoicePro.Application.Services;

public sealed class TaxRateService(
    ITaxRateRepository taxRateRepository,
    IUnitOfWork unitOfWork) : ITaxRateService
{
    public async Task<IReadOnlyList<TaxRateDto>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        var rates = await taxRateRepository.GetActiveRatesAsync(cancellationToken);
        return rates.Select(r => new TaxRateDto(r.Id, r.Name, r.RatePercentage, r.IsActive)).ToList();
    }

    public async Task<Result<TaxRateDto>> CreateAsync(CreateTaxRateRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new TaxRate
        {
            Name = request.Name.Trim(),
            RatePercentage = request.RatePercentage,
            IsActive = request.IsActive
        };

        await taxRateRepository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TaxRateDto>.Success(new TaxRateDto(entity.Id, entity.Name, entity.RatePercentage, entity.IsActive));
    }
}

public sealed class ProductService(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork) : IProductService
{
    public async Task<PagedResult<ProductDto>> GetPagedAsync(string? searchTerm, bool activeOnly, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var paged = await productRepository.SearchPagedAsync(searchTerm, activeOnly, pageNumber, pageSize, cancellationToken);
        return new PagedResult<ProductDto>
        {
            Items = paged.Items.Select(MapToDto).ToList(),
            TotalCount = paged.TotalCount,
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize
        };
    }

    public async Task<Result<ProductDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetWithTaxRatesAsync(id, cancellationToken);
        return product is null
            ? Result<ProductDto>.Failure(ErrorCodes.NotFound, ErrorCodes.ProductNotFoundMessage)
            : Result<ProductDto>.Success(MapToDto(product));
    }

    public async Task<Result<ProductDto>> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        if (await productRepository.SkuExistsAsync(request.Sku, null, cancellationToken))
            return Result<ProductDto>.Failure(ErrorCodes.DuplicateResource, ErrorCodes.DuplicateSkuMessage);

        var product = new Product
        {
            Sku = request.Sku.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            HsnSacCode = request.HsnSacCode.Trim(),
            UnitPrice = request.UnitPrice,
            IsActive = request.IsActive,
            ProductTaxRates = request.TaxRateIds
                .Distinct()
                .Select(taxId => new ProductTaxRate { TaxRateId = taxId })
                .ToList()
        };

        await productRepository.AddAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var loaded = await productRepository.GetWithTaxRatesAsync(product.Id, cancellationToken);
        return Result<ProductDto>.Success(MapToDto(loaded ?? product));
    }

    public async Task<Result<ProductDto>> UpdateAsync(UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetWithTaxRatesAsync(request.Id, cancellationToken);
        if (product is null)
            return Result<ProductDto>.Failure(ErrorCodes.NotFound, ErrorCodes.ProductNotFoundMessage);

        if (await productRepository.SkuExistsAsync(request.Sku, request.Id, cancellationToken))
            return Result<ProductDto>.Failure(ErrorCodes.DuplicateResource, ErrorCodes.DuplicateSkuMessage);

        product.Sku = request.Sku.Trim().ToUpperInvariant();
        product.Name = request.Name.Trim();
        product.Description = request.Description?.Trim();
        product.HsnSacCode = request.HsnSacCode.Trim();
        product.UnitPrice = request.UnitPrice;
        product.IsActive = request.IsActive;
        product.UpdatedAtUtc = DateTime.UtcNow;

        product.ProductTaxRates.Clear();
        foreach (var taxId in request.TaxRateIds.Distinct())
        {
            product.ProductTaxRates.Add(new ProductTaxRate { ProductId = product.Id, TaxRateId = taxId });
        }

        productRepository.Update(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var loaded = await productRepository.GetWithTaxRatesAsync(product.Id, cancellationToken);
        return Result<ProductDto>.Success(MapToDto(loaded ?? product));
    }

    private static ProductDto MapToDto(Product p) =>
        new(
            p.Id,
            p.Sku,
            p.Name,
            p.Description,
            p.HsnSacCode,
            p.UnitPrice,
            p.IsActive,
            p.ProductTaxRates
                .Where(pt => pt.TaxRate is not null)
                .Select(pt => new TaxRateDto(pt.TaxRate.Id, pt.TaxRate.Name, pt.TaxRate.RatePercentage, pt.TaxRate.IsActive))
                .ToList());
}
