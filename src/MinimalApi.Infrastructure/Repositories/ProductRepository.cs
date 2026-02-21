using Microsoft.EntityFrameworkCore;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Interfaces.Repositories;
using MinimalApi.Infrastructure.Data;

namespace MinimalApi.Infrastructure.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    public async Task<Product?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(p => p.ProductName == name, cancellationToken);
    }

    public async Task<IEnumerable<Product>> GetProductsWithStockAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(p => p.Stock.Value > 0)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
