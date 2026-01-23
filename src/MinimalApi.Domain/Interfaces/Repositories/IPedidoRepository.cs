using MinimalApi.Domain.Entities;

namespace MinimalApi.Domain.Interfaces.Repositories;

public interface IPedidoRepository : IRepository<Pedido>
{
    Task<Pedido?> ObterComItensAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Pedido> Pedidos, int TotalRegistros)> ObterPaginadoAsync(
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default);
    Task<IEnumerable<Pedido>> ObterPorClienteAsync(string nomeCliente, CancellationToken cancellationToken = default);
}
