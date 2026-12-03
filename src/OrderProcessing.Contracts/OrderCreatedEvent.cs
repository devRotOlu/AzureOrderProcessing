using System.Text.Json.Serialization;

namespace OrderProcessing.Contracts;

public sealed record OrderCreatedEvent(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid OrderId,
    Guid CustomerId,
    decimal TotalAmount,
    IReadOnlyList<OrderCreatedItem> Items) : IIntegrationEvent
{
    [JsonIgnore]
    public string MessageType => MessageTypes.OrderCreated;
}


public sealed record OrderCreatedItem(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity);