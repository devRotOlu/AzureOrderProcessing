
using Microsoft.EntityFrameworkCore;
using OrderProcessing.Application.Abstractions.Persistence;
using OrderProcessing.Domain.Entities;

namespace OrderProcessing.Infrastructure.Persistence.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly OrderProcessingDbContext _context;

    public ProductRepository(OrderProcessingDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Product>> GetByIdsAsync(
        IReadOnlyCollection<Guid> productIds,
        CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync(cancellationToken);
    }
}
