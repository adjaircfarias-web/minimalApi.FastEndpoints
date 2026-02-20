using MinimalApi.Domain.Entities;

namespace MinimalApi.Domain.Interfaces.Repositories;

public interface IPedidoRepository : IRepository<Pedido>
{
    Task<Pedido?> GetWithItemsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Pedido> Pedidos, int TotalRecords)> GetPaginatedAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<IEnumerable<Pedido>> GetByCustomerAsync(string customerName, CancellationToken cancellationToken = default);
}
