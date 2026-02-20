using MinimalApi.Domain.Entities;

namespace MinimalApi.Domain.Interfaces.Repositories;

public interface IProdutoRepository : IRepository<Produto>
{
    Task<Produto?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IEnumerable<Produto>> GetProductsWithStockAsync(CancellationToken cancellationToken = default);
}
