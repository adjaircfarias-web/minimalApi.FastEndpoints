using MinimalApi.Application.DTOs.Common;
using MinimalApi.Application.DTOs.Pedidos;
using MinimalApi.Application.Interfaces;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Exceptions;
using MinimalApi.Domain.Interfaces.Repositories;

namespace MinimalApi.Application.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IProdutoRepository _produtoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        IProdutoRepository produtoRepository,
        IUnitOfWork unitOfWork)
    {
        _pedidoRepository = pedidoRepository;
        _produtoRepository = produtoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PedidoResponse> CreateAsync(PedidoRequest request, CancellationToken cancellationToken = default)
    {
        var produto = await _produtoRepository.GetByIdAsync(request.ProductId, cancellationToken)
            ?? throw new EntityNotFoundException("Product", request.ProductId);

        if (!produto.Stock.HasEnoughStock(request.ProductQuantity))
            throw new InsufficientStockException(
                produto.ProductName,
                produto.Stock.Value,
                request.ProductQuantity);

        var pedido = Pedido.Create(request.OrderDate, request.CustomerName);
        pedido.AddItem(produto, request.ProductQuantity);

        produto.ReduceStock(request.ProductQuantity);

        await _pedidoRepository.AddAsync(pedido, cancellationToken);
        _produtoRepository.Update(produto);
        await _unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(pedido);
    }

    public async Task<PedidoResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetWithItemsAsync(id, cancellationToken);
        return pedido is null ? null : MapToResponse(pedido);
    }

    public async Task<PaginationResponse<PedidoListagemResponse>> GetPaginatedAsync(
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        var (pedidos, totalRecords) = await _pedidoRepository.GetPaginatedAsync(
            request.Page,
            request.PageSize,
            cancellationToken);

        var data = pedidos.Select(p => new PedidoListagemResponse(
            p.Id,
            p.OrderDate,
            p.CustomerName,
            p.Items.Select(i => new ProdutoPedidoResponse(
                i.Produto.ProductName,
                i.Quantidade,
                i.UnitPrice.Value
            )).ToList(),
            p.Items.Sum(i => i.Quantidade),
            p.TotalAmount.Value
        ));

        var totalPages = (int)Math.Ceiling((double)totalRecords / request.PageSize);

        return new PaginationResponse<PedidoListagemResponse>(
            data,
            request.Page,
            request.PageSize,
            totalRecords,
            totalPages
        );
    }

    public async Task<PedidoResponse> UpdateAsync(Guid id, AtualizarPedidoRequest request, CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetWithItemsAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Order", id);

        pedido.Update(request.OrderDate, request.CustomerName);

        _pedidoRepository.Update(pedido);
        await _unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(pedido);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetWithItemsAsync(id, cancellationToken);
        if (pedido is null) return false;

        foreach (var item in pedido.Items)
        {
            var produto = await _produtoRepository.GetByIdAsync(item.ProdutoId, cancellationToken);
            produto?.IncreaseStock(item.Quantidade);
        }

        _pedidoRepository.Remove(pedido);
        await _unitOfWork.CommitAsync(cancellationToken);
        return true;
    }

    private static PedidoResponse MapToResponse(Pedido pedido) => new(
        pedido.Id,
        pedido.OrderDate,
        pedido.CustomerName,
        pedido.Items.Select(i => new ItemPedidoResponse(
            i.ProdutoId,
            i.Produto.ProductName,
            i.Quantidade,
            i.UnitPrice.Value,
            i.TotalAmount.Value
        )).ToList(),
        pedido.TotalAmount.Value,
        pedido.CreatedAt
    );
}
