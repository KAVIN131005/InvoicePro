using InvoicePro.Messaging.Events;
using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;

namespace InvoicePro.Functions.Functions;

public sealed class OverdueInvoiceFunctions(ILogger<OverdueInvoiceFunctions> logger)
{
    /// <summary>
    /// Timer-triggered Azure Function running daily at 09:00 UTC to check overdue invoices.
    /// </summary>
    [Function(nameof(CheckOverdueInvoicesTimer))]
    public async Task CheckOverdueInvoicesTimer(
        [TimerTrigger("0 0 9 * * *")] TimerInfo timer,
        [DurableClient] DurableTaskClient durableClient)
    {
        logger.LogInformation("CheckOverdueInvoicesTimer executed at {UtcNow}", DateTime.UtcNow);

        var sampleEvent = new InvoiceOverdueEvent(
            Guid.NewGuid(), "INV-2026-0001", Guid.NewGuid(),
            "Sample Customer", "customer@example.com", 1500m,
            DateTime.UtcNow.AddDays(-5), DateTime.UtcNow);

        var instanceId = $"reminder-{sampleEvent.InvoiceId:N}-{DateTime.UtcNow:yyyyMMdd}";
        await durableClient.ScheduleNewOrchestrationInstanceAsync(
            nameof(OverdueReminderOrchestrator),
            sampleEvent,
            new StartOrchestrationOptions { InstanceId = instanceId });
    }

    /// <summary>
    /// Durable Function orchestrator ensuring idempotent reminder dispatch.
    /// </summary>
    [Function(nameof(OverdueReminderOrchestrator))]
    public static async Task<string> OverdueReminderOrchestrator(
        [OrchestrationTrigger] TaskOrchestrationContext context)
    {
        var overdueEvent = context.GetInput<InvoiceOverdueEvent>();
        if (overdueEvent is null) return "No payload";

        var result = await context.CallActivityAsync<string>(nameof(SendPoliteReminderActivity), overdueEvent);
        return result;
    }

    [Function(nameof(SendPoliteReminderActivity))]
    public string SendPoliteReminderActivity([ActivityTrigger] InvoiceOverdueEvent evt)
    {
        logger.LogInformation(
            "Prepared overdue reminder for {InvoiceNumber} ({CustomerName}, Balance: {BalanceDue})",
            evt.InvoiceNumber, evt.CustomerName, evt.BalanceDue);

        return $"Reminder logged for {evt.InvoiceNumber}";
    }
}
