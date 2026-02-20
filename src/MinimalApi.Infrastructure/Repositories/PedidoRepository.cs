using Microsoft.EntityFrameworkCore;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Interfaces.Repositories;
using MinimalApi.Infrastructure.Data;

namespace MinimalApi.Infrastructure.Repositories;

public class PedidoRepository : Repository<Pedido>, IPedidoRepository
{
    public PedidoRepository(AppDbContext context) : base(context) { }

    public async Task<Pedido?> GetWithItemsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Items)
                .ThenInclude(i => i.Produto)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<(IEnumerable<Pedido> Pedidos, int TotalRecords)> GetPaginatedAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(p => p.Items)
                .ThenInclude(i => i.Produto)
            .OrderByDescending(p => p.OrderDate)
            .AsNoTracking();

        var totalRecords = await query.CountAsync(cancellationToken);

        var pedidos = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (pedidos, totalRecords);
    }

    public async Task<IEnumerable<Pedido>> GetByCustomerAsync(string customerName, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Items)
                .ThenInclude(i => i.Produto)
            .Where(p => p.CustomerName.Contains(customerName))
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
