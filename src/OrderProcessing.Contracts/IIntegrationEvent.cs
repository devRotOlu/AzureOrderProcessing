namespace OrderProcessing.Contracts;

public interface IIntegrationEvent
{
    Guid EventId { get; }

    DateTime OccurredAtUtc { get; }

    string MessageType { get; }
}