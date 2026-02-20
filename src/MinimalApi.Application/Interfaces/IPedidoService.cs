using MinimalApi.Application.DTOs.Common;
using MinimalApi.Application.DTOs.Pedidos;

namespace MinimalApi.Application.Interfaces;

public interface IPedidoService
{
    Task<PedidoResponse> CreateAsync(PedidoRequest request, CancellationToken cancellationToken = default);
    Task<PedidoResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PaginationResponse<PedidoListagemResponse>> GetPaginatedAsync(PaginationRequest request, CancellationToken cancellationToken = default);
    Task<PedidoResponse> UpdateAsync(Guid id, AtualizarPedidoRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
