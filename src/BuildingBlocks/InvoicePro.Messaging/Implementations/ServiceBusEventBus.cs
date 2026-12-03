using System.Text.Json;
using Azure.Messaging.ServiceBus;
using InvoicePro.Messaging.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InvoicePro.Messaging.Implementations;

public sealed class MessagingOptions
{
    public const string SectionName = "Messaging";
    public string Provider { get; set; } = "Local";
    public string AzureServiceBusConnection { get; set; } = string.Empty;
}

/// <summary>
/// Dual-mode event bus: uses Azure Service Bus when configured, or logs/dispatches locally for zero-cost development.
/// </summary>
public sealed class ServiceBusEventBus(
    IOptions<MessagingOptions> options,
    ILogger<ServiceBusEventBus> logger) : IEventBus
{
    public async Task PublishAsync<TEvent>(TEvent @event, string topicOrQueueName, CancellationToken cancellationToken = default)
        where TEvent : class
    {
        var payload = JsonSerializer.Serialize(@event);
        var conn = options.Value.AzureServiceBusConnection;

        if (!string.IsNullOrWhiteSpace(conn) &&
            string.Equals(options.Value.Provider, "AzureServiceBus", StringComparison.OrdinalIgnoreCase))
        {
            await using var client = new ServiceBusClient(conn);
            await using var sender = client.CreateSender(topicOrQueueName);
            await sender.SendMessageAsync(new ServiceBusMessage(payload) { ContentType = "application/json" }, cancellationToken);
            logger.LogInformation("Published {EventType} to Azure Service Bus queue/topic {Target}", typeof(TEvent).Name, topicOrQueueName);
            return;
        }

        logger.LogInformation("[Local EventBus] Published {EventType} to {Target}: {Payload}", typeof(TEvent).Name, topicOrQueueName, payload);
    }
}
