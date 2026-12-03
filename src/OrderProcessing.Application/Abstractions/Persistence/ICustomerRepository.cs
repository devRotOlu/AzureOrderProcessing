using OrderProcessing.Domain.Entities;

namespace OrderProcessing.Application.Abstractions.Persistence;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);
}

