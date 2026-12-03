namespace InvoicePro.Application.DTOs;

public sealed record CustomerDto(
    Guid Id,
    string Name,
    string Email,
    string Phone,
    string? Gstin,
    string StateCode,
    string BillingAddress,
    decimal CreditLimit,
    DateTime CreatedAtUtc);

public sealed record CreateCustomerRequest(
    string Name,
    string Email,
    string Phone,
    string? Gstin,
    string StateCode,
    string BillingAddress,
    decimal CreditLimit);

public sealed record UpdateCustomerRequest(
    Guid Id,
    string Name,
    string Email,
    string Phone,
    string? Gstin,
    string StateCode,
    string BillingAddress,
    decimal CreditLimit);
