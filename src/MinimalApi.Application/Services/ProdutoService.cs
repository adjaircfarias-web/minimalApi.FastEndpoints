using MinimalApi.Application.DTOs.Produtos;
using MinimalApi.Application.Interfaces;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Exceptions;
using MinimalApi.Domain.Interfaces.Repositories;

namespace MinimalApi.Application.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _produtoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProdutoService(IProdutoRepository produtoRepository, IUnitOfWork unitOfWork)
    {
        _produtoRepository = produtoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProdutoResponse> CreateAsync(ProdutoRequest request, CancellationToken cancellationToken = default)
    {
        var produto = Produto.Create(
            request.ProductName,
            request.Price,
            request.Quantity,
            request.Amount,
            request.Description
        );

        await _produtoRepository.AddAsync(produto, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(produto);
    }

    public async Task<ProdutoResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var produto = await _produtoRepository.GetByIdAsync(id, cancellationToken);
        return produto is null ? null : MapToResponse(produto);
    }

    public async Task<IEnumerable<ProdutoResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var produtos = await _produtoRepository.GetAllAsync(cancellationToken);
        return produtos.Select(MapToResponse);
    }

    public async Task<ProdutoResponse> UpdateAsync(Guid id, AtualizarProdutoRequest request, CancellationToken cancellationToken = default)
    {
        var produto = await _produtoRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Product", id);

        produto.Update(
            request.ProductName,
            request.Price,
            request.Quantity,
            request.Amount,
            request.Description
        );

        _produtoRepository.Update(produto);
        await _unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(produto);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var produto = await _produtoRepository.GetByIdAsync(id, cancellationToken);
        if (produto is null) return false;

        _produtoRepository.Remove(produto);
        await _unitOfWork.CommitAsync(cancellationToken);
        return true;
    }

    private static ProdutoResponse MapToResponse(Produto produto) => new(
        produto.Id,
        produto.ProductName,
        produto.Price.Value,
        produto.Stock.Value,
        produto.Amount.Value,
        produto.Description,
        produto.CreatedAt,
        produto.UpdatedAt
    );
}
