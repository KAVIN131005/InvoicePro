namespace InvoicePro.Messaging.Events;

public sealed record InvoiceOverdueEvent(
    Guid InvoiceId,
    string InvoiceNumber,
    Guid CustomerId,
    string CustomerName,
    string CustomerEmail,
    decimal BalanceDue,
    DateTime DueDateUtc,
    DateTime PublishedAtUtc);
