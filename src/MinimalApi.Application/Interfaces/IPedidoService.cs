using MinimalApi.Application.DTOs.Common;
using MinimalApi.Application.DTOs.Pedidos;

namespace MinimalApi.Application.Interfaces;

public interface IPedidoService
{
    Task<PedidoResponse> CriarAsync(PedidoRequest request, CancellationToken cancellationToken = default);
    Task<PedidoResponse?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PaginacaoResponse<PedidoListagemResponse>> ListarPaginadoAsync(PaginacaoRequest request, CancellationToken cancellationToken = default);
    Task<PedidoResponse> AtualizarAsync(Guid id, AtualizarPedidoRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeletarAsync(Guid id, CancellationToken cancellationToken = default);
}
