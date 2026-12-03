using System.ComponentModel.DataAnnotations;
using InvoicePro.Application.DTOs;
using InvoicePro.Domain.Enums;
using InvoicePro.Web.Constants;
using InvoicePro.Web.Validation;
using Microsoft.AspNetCore.Mvc;

namespace InvoicePro.Web.ViewModels;

public sealed class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public sealed class RegisterViewModel
{
    [Required, StringLength(120, MinimumLength = 2)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, Phone]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(10, MinimumLength = 2)]
    [Display(Name = "State Code")]
    public string StateCode { get; set; } = "29";

    [Required, StringLength(500)]
    [Display(Name = "Billing Address")]
    public string BillingAddress { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = ValidationMessages.PasswordsDoNotMatch)]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public sealed class SettingsViewModel
{
    public Guid Id { get; set; }

    [Required, StringLength(200)]
    [Display(Name = "Business Name")]
    public string BusinessName { get; set; } = string.Empty;

    [Required, Gstin]
    [Display(Name = "Business GSTIN")]
    public string Gstin { get; set; } = string.Empty;

    [Required, StringLength(10)]
    [Display(Name = "State Code")]
    public string StateCode { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Address { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, Phone]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(10)]
    [Display(Name = "Invoice Prefix")]
    public string InvoicePrefix { get; set; } = "INV";

    public IReadOnlyList<string> Accountants { get; set; } = [];
    public string? NewAccountantName { get; set; }
    public string? NewAccountantEmail { get; set; }
    public string? NewAccountantPassword { get; set; }
}

public sealed class PaymentsPageViewModel
{
    public IReadOnlyList<PaymentDto> Payments { get; set; } = [];
    public IReadOnlyList<InvoiceDto> OpenInvoices { get; set; } = [];
    public RecordPaymentViewModel NewPayment { get; set; } = new();
}

public sealed class ReportsViewModel
{
    public decimal TotalBilled { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal TotalOutstanding { get; set; }
    public IReadOnlyList<ReceivablesAgeingDto> AgeingRows { get; set; } = [];
    public IReadOnlyList<InvoiceDto> Invoices { get; set; } = [];
}

public sealed class CustomerPortalViewModel
{
    public CustomerDto? Customer { get; set; }
    public int TotalInvoices { get; set; }
    public int PaidInvoices { get; set; }
    public int PendingInvoices { get; set; }
    public decimal TotalBilled { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal OutstandingBalance { get; set; }
    public decimal OverdueAmount { get; set; }
    public bool OnlinePaymentEnabled { get; set; } = true;
    public IReadOnlyList<InvoiceDto> Invoices { get; set; } = [];
    public IReadOnlyList<PaymentDto> Payments { get; set; } = [];
}

public sealed class CustomerFormViewModel : IValidatableObject
{
    public Guid? Id { get; set; }

    [Required, StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    [Remote(action: "CheckEmail", controller: "Customers", AdditionalFields = nameof(Id), ErrorMessage = ValidationMessages.EmailAlreadyInUse)]
    public string Email { get; set; } = string.Empty;

    [Required, Phone, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Gstin]
    [Display(Name = "GSTIN")]
    public string? Gstin { get; set; }

    [Required, StringLength(10, MinimumLength = 2)]
    [Display(Name = "State Code")]
    public string StateCode { get; set; } = string.Empty;

    [Required, StringLength(500)]
    [Display(Name = "Billing Address")]
    public string BillingAddress { get; set; } = string.Empty;

    [Range(0, 100000000)]
    [Display(Name = "Credit Limit")]
    public decimal CreditLimit { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(Gstin) && !Gstin.StartsWith(StateCode, StringComparison.OrdinalIgnoreCase))
        {
            yield return new ValidationResult(
                "GSTIN prefix (first 2 digits) must match the State Code.",
                [nameof(Gstin), nameof(StateCode)]);
        }
    }
}

public sealed class ProductFormViewModel
{
    public Guid? Id { get; set; }

    [Required, StringLength(50)]
    public string Sku { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required, StringLength(20)]
    [Display(Name = "HSN/SAC Code")]
    public string HsnSacCode { get; set; } = string.Empty;

    [Range(0.01, 100000000)]
    [Display(Name = "Unit Price")]
    public decimal UnitPrice { get; set; }

    public bool IsActive { get; set; } = true;

    [Display(Name = "Applicable Tax Rates")]
    public List<Guid> SelectedTaxRateIds { get; set; } = [];
    public IReadOnlyList<TaxRateDto> AvailableTaxRates { get; set; } = [];
}

public sealed class TaxRateFormViewModel
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 100)]
    [Display(Name = "Rate (%)")]
    public decimal RatePercentage { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed class InvoiceLineInputViewModel
{
    [Required]
    public Guid ProductId { get; set; }

    [Range(0.01, 100000)]
    public decimal Quantity { get; set; } = 1;
}

public sealed class InvoiceCreateViewModel : IValidatableObject
{
    [Required]
    [Display(Name = "Customer")]
    public Guid CustomerId { get; set; }

    [Required, DataType(DataType.Date)]
    [Display(Name = "Issue Date")]
    public DateTime IssueDate { get; set; } = DateTime.UtcNow.Date;

    [Required, DataType(DataType.Date)]
    [Display(Name = "Due Date")]
    public DateTime DueDate { get; set; } = DateTime.UtcNow.Date.AddDays(30);

    [StringLength(500)]
    public string? Notes { get; set; }

    public List<InvoiceLineInputViewModel> Lines { get; set; } = [new()];
    public IReadOnlyList<CustomerDto> Customers { get; set; } = [];
    public IReadOnlyList<ProductDto> Products { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DueDate < IssueDate)
        {
            yield return new ValidationResult(ValidationMessages.DueDateBeforeIssueDate, [nameof(DueDate)]);
        }

        if (Lines is null || Lines.Count == 0 || Lines.All(l => l.ProductId == Guid.Empty))
        {
            yield return new ValidationResult(ValidationMessages.AtLeastOneLineRequired, [nameof(Lines)]);
        }
    }
}

public sealed class RecordPaymentViewModel
{
    [Required]
    public Guid InvoiceId { get; set; }

    [Range(0.01, 100000000)]
    public decimal Amount { get; set; }

    [Required]
    [Display(Name = "Payment Method")]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.BankTransfer;

    [Required, DataType(DataType.Date)]
    [Display(Name = "Payment Date")]
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow.Date;

    [StringLength(100)]
    [Display(Name = "Reference Number")]
    public string? ReferenceNumber { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}

public sealed class DashboardTopCustomerItem
{
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalBilled { get; set; }
    public decimal BalanceDue { get; set; }
}

public sealed class DashboardViewModel
{
    public int TotalCustomers { get; set; }
    public int TotalProducts { get; set; }
    public int OpenInvoices { get; set; }
    public int PaidInvoices { get; set; }
    public int PendingInvoices { get; set; }
    public int PartialInvoices { get; set; }
    public int DraftInvoices { get; set; }
    public int CancelledInvoices { get; set; }
    public int OverdueInvoices { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal TotalOutstanding { get; set; }
    public decimal TotalOverdueAmount { get; set; }
    public decimal TotalCgst { get; set; }
    public decimal TotalSgst { get; set; }
    public decimal TotalIgst { get; set; }
    public IReadOnlyList<string> MonthlyLabels { get; set; } = [];
    public IReadOnlyList<decimal> MonthlyRevenue { get; set; } = [];
    public IReadOnlyList<decimal> MonthlyCollected { get; set; } = [];
    public IReadOnlyList<InvoiceDto> RecentInvoices { get; set; } = [];
    public IReadOnlyList<PaymentDto> RecentPayments { get; set; } = [];
    public IReadOnlyList<DashboardTopCustomerItem> TopCustomers { get; set; } = [];
    public IReadOnlyList<InvoiceDto> OverdueSummary { get; set; } = [];
}
