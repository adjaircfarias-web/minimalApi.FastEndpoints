using Microsoft.EntityFrameworkCore;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Interfaces.Repositories;
using MinimalApi.Infrastructure.Data;

namespace MinimalApi.Infrastructure.Repositories;

public class PedidoRepository : Repository<Pedido>, IPedidoRepository
{
    public PedidoRepository(AppDbContext context) : base(context) { }

    public async Task<Pedido?> ObterComItensAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<(IEnumerable<Pedido> Pedidos, int TotalRegistros)> ObterPaginadoAsync(
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
            .OrderByDescending(p => p.DataPedido)
            .AsNoTracking();

        var totalRegistros = await query.CountAsync(cancellationToken);

        var pedidos = await query
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancellationToken);

        return (pedidos, totalRegistros);
    }

    public async Task<IEnumerable<Pedido>> ObterPorClienteAsync(string nomeCliente, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
            .Where(p => p.NomeCliente.Contains(nomeCliente))
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
