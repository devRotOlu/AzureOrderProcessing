namespace OrderProcessing.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string SKU { get; private set; } = string.Empty;

    public decimal UnitPrice { get; private set; }

    public bool IsActive { get; private set; }

    private Product() { }

    public Product(string name, string sku, decimal unitPrice)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("Product SKU is required.");

        if (unitPrice < 0)
            throw new ArgumentException("Product price cannot be negative.");

        Id = Guid.NewGuid();
        Name = name;
        SKU = sku;
        UnitPrice = unitPrice;
        IsActive = true;
    }

    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice < 0)
            throw new ArgumentException("Product price cannot be negative.");

        UnitPrice = newPrice;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}