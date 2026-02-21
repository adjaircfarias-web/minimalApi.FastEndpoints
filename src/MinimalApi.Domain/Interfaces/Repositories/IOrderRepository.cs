using MinimalApi.Domain.Entities;

namespace MinimalApi.Domain.Interfaces.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetWithItemsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Order> Orders, int TotalRecords)> GetPaginatedAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<IEnumerable<Order>> GetByCustomerAsync(string customerName, CancellationToken cancellationToken = default);
}
