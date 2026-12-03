
using Microsoft.EntityFrameworkCore;
using OrderProcessing.Application.Abstractions.Persistence;
using OrderProcessing.Domain.Entities;
using OrderProcessing.Infrastructure.Persistence.Outbox;

namespace OrderProcessing.Infrastructure.Persistence;

public class OrderProcessingDbContext : DbContext,IUnitOfWork
{
    public OrderProcessingDbContext(
        DbContextOptions<OrderProcessingDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(OrderProcessingDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
