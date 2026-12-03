using OrderProcessing.Contracts;

namespace OrderProcessing.Application.Abstractions.Messaging;

public interface IOutbox
{
    void Enqueue<TEvent>(TEvent integrationEvent)
        where TEvent : IIntegrationEvent;
}