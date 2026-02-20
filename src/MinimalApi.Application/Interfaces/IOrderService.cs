using MinimalApi.Application.DTOs.Common;
using MinimalApi.Application.DTOs.Orders;

namespace MinimalApi.Application.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CreateAsync(OrderRequest request, CancellationToken cancellationToken = default);
    Task<OrderResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PaginationResponse<OrderListResponse>> GetPaginatedAsync(PaginationRequest request, CancellationToken cancellationToken = default);
    Task<OrderResponse> UpdateAsync(Guid id, UpdateOrderRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
