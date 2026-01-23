using MinimalApi.Domain.Entities;

namespace MinimalApi.Domain.Interfaces.Repositories;

public interface IProdutoRepository : IRepository<Produto>
{
    Task<Produto?> ObterPorNomeAsync(string nome, CancellationToken cancellationToken = default);
    Task<IEnumerable<Produto>> ObterProdutosComEstoqueAsync(CancellationToken cancellationToken = default);
}
