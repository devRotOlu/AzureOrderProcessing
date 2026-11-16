using OrderProcessing.Domain.Enums;

namespace OrderProcessing.Domain.Entities;

public class Order
{
    private readonly List<OrderItem> _items = new();

    public Guid Id { get; private set; }

    public Guid CustomerId { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public OrderStatus Status { get; private set; }

    public decimal TotalAmount => _items.Sum(item => item.LineTotal);

    public DateTime CreatedAtUtc { get; private set; }

    private Order() { }

    public Order(Guid customerId)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer ID is required.");

        Id = Guid.NewGuid();
        CustomerId = customerId;
        Status = OrderStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddItem(Product product, int quantity)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException(
                "Items can only be added to pending orders.");

        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (!product.IsActive)
            throw new InvalidOperationException(
                "Cannot add an inactive product to an order.");

        if (quantity <= 0)
            throw new ArgumentException(
                "Quantity must be greater than zero.");

        var existingItem = _items.FirstOrDefault(
            item => item.ProductId == product.Id);

        if (existingItem != null)
        {
            existingItem.IncreaseQuantity(quantity);
            return;
        }

        _items.Add(new OrderItem(Id, product, quantity));
    }

    public void StartProcessing()
    {
        EnsureStatus(OrderStatus.Pending);

        if (!_items.Any())
            throw new InvalidOperationException(
                "Cannot process an empty order.");

        Status = OrderStatus.Processing;
    }

    public void Confirm()
    {
        EnsureStatus(OrderStatus.Processing);
        Status = OrderStatus.Confirmed;
    }

    public void MarkPaymentFailed()
    {
        EnsureStatus(OrderStatus.Processing);
        Status = OrderStatus.PaymentFailed;
    }

    public void Cancel()
    {
        if (Status != OrderStatus.Pending &&
            Status != OrderStatus.PaymentFailed)
        {
            throw new InvalidOperationException(
                "Only pending or payment-failed orders can be cancelled.");
        }

        Status = OrderStatus.Cancelled;
    }

    public void Complete()
    {
        EnsureStatus(OrderStatus.Confirmed);
        Status = OrderStatus.Completed;
    }

    private void EnsureStatus(OrderStatus expectedStatus)
    {
        if (Status != expectedStatus)
        {
            throw new InvalidOperationException(
                $"Invalid order operation. Expected status: {expectedStatus}, Current status: {Status}.");
        }
    }
}