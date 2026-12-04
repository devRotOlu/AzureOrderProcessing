
using Microsoft.EntityFrameworkCore;
using OrderProcessing.Domain.Entities;
using OrderProcessing.Infrastructure.Persistence;

namespace OrderProcessing.API.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        OrderProcessingDbContext context)
    {
        if (!await context.Customers.AnyAsync())
        {
            context.Customers.AddRange(
                new Customer("Olumide Rotimi", "olumide@example.com"),
                new Customer("John Doe", "john@example.com")
            );
        }

        if (!await context.Products.AnyAsync())
        {
            context.Products.AddRange(
                new Product("Laptop", "LAP-001", 850000m),
                new Product("Wireless Mouse", "MOU-001", 15000m),
                new Product("Mechanical Keyboard", "KEY-001", 45000m)
            );
        }

        await context.SaveChangesAsync();

        var customers = await context.Customers
            .AsNoTracking()
            .ToListAsync();

        var products = await context.Products
            .AsNoTracking()
            .ToListAsync();

        Console.WriteLine("\n--- SAMPLE CUSTOMERS ---");

        foreach (var customer in customers)
        {
            Console.WriteLine(
                $"{customer.FullName}: {customer.Id}");
        }

        Console.WriteLine("\n--- SAMPLE PRODUCTS ---");

        foreach (var product in products)
        {
            Console.WriteLine(
                $"{product.Name} ({product.UnitPrice}): {product.Id}");
        }
    }
}
