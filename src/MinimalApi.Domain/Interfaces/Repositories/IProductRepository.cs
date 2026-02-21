using MinimalApi.Domain.Entities;

namespace MinimalApi.Domain.Interfaces.Repositories;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IEnumerable<Product>> GetProductsWithStockAsync(CancellationToken cancellationToken = default);
}
