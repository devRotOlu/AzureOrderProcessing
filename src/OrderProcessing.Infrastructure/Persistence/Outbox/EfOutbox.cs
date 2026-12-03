using System.Text.Json;
using OrderProcessing.Application.Abstractions.Messaging;
using OrderProcessing.Contracts;

namespace OrderProcessing.Infrastructure.Persistence.Outbox;

public class EfOutbox : IOutbox
{
    private readonly OrderProcessingDbContext _context;

    public EfOutbox(OrderProcessingDbContext context)
    {
        _context = context;
    }

    public void Enqueue<TEvent>(TEvent integrationEvent)
        where TEvent : IIntegrationEvent
    {
        var payload = JsonSerializer.Serialize(
            integrationEvent,
            ContractJson.Options);

        _context.OutboxMessages.Add(new OutboxMessage(
            integrationEvent.EventId,
            integrationEvent.MessageType,
            payload,
            integrationEvent.OccurredAtUtc));
    }
}