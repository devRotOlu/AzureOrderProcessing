using OrderProcessing.Domain.Entities;

namespace OrderProcessing.Application.Abstractions.Persistence;

public interface IOrderRepository
{
    Task AddAsync(
        Order order,
        CancellationToken cancellationToken = default);
}