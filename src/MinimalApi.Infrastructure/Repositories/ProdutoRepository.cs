using Microsoft.EntityFrameworkCore;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Interfaces.Repositories;
using MinimalApi.Infrastructure.Data;

namespace MinimalApi.Infrastructure.Repositories;

public class ProdutoRepository : Repository<Produto>, IProdutoRepository
{
    public ProdutoRepository(AppDbContext context) : base(context) { }

    public async Task<Produto?> ObterPorNomeAsync(string nome, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(p => p.NomeProduto == nome, cancellationToken);
    }

    public async Task<IEnumerable<Produto>> ObterProdutosComEstoqueAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(p => p.Quantidade.Valor > 0)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
