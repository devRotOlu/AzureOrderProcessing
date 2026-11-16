
using Microsoft.EntityFrameworkCore;
using OrderProcessing.Application.Abstractions.Persistence;
using OrderProcessing.Domain.Entities;

namespace OrderProcessing.Infrastructure.Persistence.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly OrderProcessingDbContext _context;

    public CustomerRepository(OrderProcessingDbContext context)
    {
        _context = context;
    }

    public Task<Customer?> GetByIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        return _context.Customers
            .FirstOrDefaultAsync(
                c => c.Id == customerId,
                cancellationToken);
    }
}
