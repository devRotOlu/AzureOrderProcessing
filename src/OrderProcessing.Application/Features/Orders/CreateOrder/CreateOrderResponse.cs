using OrderProcessing.Domain.Enums;

namespace OrderProcessing.Application.Features.Orders.CreateOrder;

public record CreateOrderResponse(
    Guid OrderId,
    Guid CustomerId,
    decimal TotalAmount,
    OrderStatus Status,
    DateTime CreatedAtUtc
);