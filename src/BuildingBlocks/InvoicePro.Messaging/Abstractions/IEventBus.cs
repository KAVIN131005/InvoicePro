namespace InvoicePro.Messaging.Abstractions;

public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent @event, string topicOrQueueName, CancellationToken cancellationToken = default)
        where TEvent : class;
}
