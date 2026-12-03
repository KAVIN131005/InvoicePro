namespace InvoicePro.Application.DTOs;

public sealed record TaxRateDto(
    Guid Id,
    string Name,
    decimal RatePercentage,
    bool IsActive);

public sealed record CreateTaxRateRequest(
    string Name,
    decimal RatePercentage,
    bool IsActive = true);

public sealed record ProductDto(
    Guid Id,
    string Sku,
    string Name,
    string? Description,
    string HsnSacCode,
    decimal UnitPrice,
    bool IsActive,
    IReadOnlyList<TaxRateDto> TaxRates);

public sealed record CreateProductRequest(
    string Sku,
    string Name,
    string? Description,
    string HsnSacCode,
    decimal UnitPrice,
    bool IsActive,
    IReadOnlyList<Guid> TaxRateIds);

public sealed record UpdateProductRequest(
    Guid Id,
    string Sku,
    string Name,
    string? Description,
    string HsnSacCode,
    decimal UnitPrice,
    bool IsActive,
    IReadOnlyList<Guid> TaxRateIds);
