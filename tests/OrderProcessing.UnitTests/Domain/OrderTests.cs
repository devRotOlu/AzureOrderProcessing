
using OrderProcessing.Domain.Entities;
using OrderProcessing.Domain.Enums;

namespace OrderProcessing.UnitTests.Domain;

public class OrderTests
{
    private readonly Guid _customerId = Guid.NewGuid();

    private Product CreateProduct(
        string name = "Laptop",
        string sku = "LAP-001",
        decimal price = 500000m)
    {
        return new Product(name, sku, price);
    }

    [Fact]
    public void Constructor_ShouldCreatePendingOrder()
    {
        // Act
        var order = new Order(_customerId);

        // Assert
        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.Equal(_customerId, order.CustomerId);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.TotalAmount);
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyCustomerId()
    {
        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => new Order(Guid.Empty));

        // Assert
        Assert.Contains("Customer ID", exception.Message);
    }

    [Fact]
    public void AddItem_ShouldAddProductToOrder()
    {
        // Arrange
        var order = new Order(_customerId);
        var product = CreateProduct();

        // Act
        order.AddItem(product, 2);

        // Assert
        Assert.Single(order.Items);
        Assert.Equal(1000000m, order.TotalAmount);
    }

    [Fact]
    public void AddItem_ShouldIncreaseQuantity_WhenProductAlreadyExists()
    {
        // Arrange
        var order = new Order(_customerId);
        var product = CreateProduct();

        // Act
        order.AddItem(product, 2);
        order.AddItem(product, 3);

        // Assert
        Assert.Single(order.Items);
        Assert.Equal(5, order.Items.First().Quantity);
        Assert.Equal(2500000m, order.TotalAmount);
    }

    [Fact]
    public void AddItem_ShouldRejectInactiveProduct()
    {
        // Arrange
        var order = new Order(_customerId);
        var product = CreateProduct();

        product.Deactivate();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => order.AddItem(product, 1));
    }

    [Fact]
    public void AddItem_ShouldRejectZeroOrNegativeQuantity()
    {
        // Arrange
        var order = new Order(_customerId);
        var product = CreateProduct();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => order.AddItem(product, 0));

        Assert.Throws<ArgumentException>(
            () => order.AddItem(product, -1));
    }

    [Fact]
    public void StartProcessing_ShouldChangeStatusToProcessing()
    {
        // Arrange
        var order = new Order(_customerId);
        order.AddItem(CreateProduct(), 1);

        // Act
        order.StartProcessing();

        // Assert
        Assert.Equal(OrderStatus.Processing, order.Status);
    }

    [Fact]
    public void StartProcessing_ShouldRejectEmptyOrder()
    {
        // Arrange
        var order = new Order(_customerId);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => order.StartProcessing());
    }

    [Fact]
    public void Confirm_ShouldChangeProcessingOrderToConfirmed()
    {
        // Arrange
        var order = new Order(_customerId);
        order.AddItem(CreateProduct(), 1);
        order.StartProcessing();

        // Act
        order.Confirm();

        // Assert
        Assert.Equal(OrderStatus.Confirmed, order.Status);
    }

    [Fact]
    public void Confirm_ShouldRejectPendingOrder()
    {
        // Arrange
        var order = new Order(_customerId);
        order.AddItem(CreateProduct(), 1);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => order.Confirm());
    }

    [Fact]
    public void MarkPaymentFailed_ShouldChangeStatusToPaymentFailed()
    {
        // Arrange
        var order = new Order(_customerId);
        order.AddItem(CreateProduct(), 1);
        order.StartProcessing();

        // Act
        order.MarkPaymentFailed();

        // Assert
        Assert.Equal(OrderStatus.PaymentFailed, order.Status);
    }

    [Fact]
    public void Cancel_ShouldCancelPendingOrder()
    {
        // Arrange
        var order = new Order(_customerId);

        // Act
        order.Cancel();

        // Assert
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void Complete_ShouldRejectUnconfirmedOrder()
    {
        // Arrange
        var order = new Order(_customerId);
        order.AddItem(CreateProduct(), 1);
        order.StartProcessing();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => order.Complete());
    }

    [Fact]
    public void Complete_ShouldCompleteConfirmedOrder()
    {
        // Arrange
        var order = new Order(_customerId);
        order.AddItem(CreateProduct(), 1);
        order.StartProcessing();
        order.Confirm();

        // Act
        order.Complete();

        // Assert
        Assert.Equal(OrderStatus.Completed, order.Status);
    }

    [Fact]
    public void OrderItem_ShouldRetainOriginalPrice_WhenProductPriceChanges()
    {
        // Arrange
        var order = new Order(_customerId);
        var product = CreateProduct(price: 500000m);

        order.AddItem(product, 2);

        // Act
        product.UpdatePrice(600000m);

        // Assert
        Assert.Equal(1000000m, order.TotalAmount);
    }
}
