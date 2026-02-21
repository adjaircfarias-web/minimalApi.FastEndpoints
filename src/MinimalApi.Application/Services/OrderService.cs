using MinimalApi.Application.DTOs.Common;
using MinimalApi.Application.DTOs.Orders;
using MinimalApi.Application.Interfaces;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Exceptions;
using MinimalApi.Domain.Interfaces.Repositories;

namespace MinimalApi.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderResponse> CreateAsync(OrderRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken)
            ?? throw new EntityNotFoundException("Product", request.ProductId);

        if (!product.Stock.HasEnoughStock(request.ProductQuantity))
            throw new InsufficientStockException(
                product.ProductName,
                product.Stock.Value,
                request.ProductQuantity);

        var order = Order.Create(request.OrderDate, request.CustomerName);
        order.AddItem(product, request.ProductQuantity);

        product.ReduceStock(request.ProductQuantity);

        await _orderRepository.AddAsync(order, cancellationToken);
        _productRepository.Update(product);
        await _unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(order);
    }

    public async Task<OrderResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetWithItemsAsync(id, cancellationToken);
        return order is null ? null : MapToResponse(order);
    }

    public async Task<PaginationResponse<OrderListResponse>> GetPaginatedAsync(
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        var (orders, totalRecords) = await _orderRepository.GetPaginatedAsync(
            request.Page,
            request.PageSize,
            cancellationToken);

        var data = orders.Select(o => new OrderListResponse(
            o.Id,
            o.OrderDate,
            o.CustomerName,
            o.Items.Select(i => new ProductOrderResponse(
                i.Product.ProductName,
                i.Quantity,
                i.UnitPrice.Value
            )).ToList(),
            o.Items.Sum(i => i.Quantity),
            o.TotalAmount.Value
        ));

        var totalPages = (int)Math.Ceiling((double)totalRecords / request.PageSize);

        return new PaginationResponse<OrderListResponse>(
            data,
            request.Page,
            request.PageSize,
            totalRecords,
            totalPages
        );
    }

    public async Task<OrderResponse> UpdateAsync(Guid id, UpdateOrderRequest request, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetWithItemsAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Order", id);

        order.Update(request.OrderDate, request.CustomerName);

        _orderRepository.Update(order);
        await _unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(order);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetWithItemsAsync(id, cancellationToken);
        if (order is null) return false;

        foreach (var item in order.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId, cancellationToken);
            product?.IncreaseStock(item.Quantity);
        }

        _orderRepository.Remove(order);
        await _unitOfWork.CommitAsync(cancellationToken);
        return true;
    }

    private static OrderResponse MapToResponse(Order order) => new(
        order.Id,
        order.OrderDate,
        order.CustomerName,
        order.Items.Select(i => new ItemOrderResponse(
            i.ProductId,
            i.Product.ProductName,
            i.Quantity,
            i.UnitPrice.Value,
            i.TotalAmount.Value
        )).ToList(),
        order.TotalAmount.Value,
        order.CreatedAt
    );
}
