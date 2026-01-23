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

    public async Task<ProdutoResponse> CriarAsync(ProdutoRequest request, CancellationToken cancellationToken = default)
    {
        var produto = Produto.Criar(
            request.NomeProduto,
            request.Preco,
            request.Quantidade,
            request.Valor,
            request.Descricao
        );

        await _produtoRepository.AdicionarAsync(produto, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(produto);
    }

    public async Task<ProdutoResponse?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var produto = await _produtoRepository.ObterPorIdAsync(id, cancellationToken);
        return produto is null ? null : MapToResponse(produto);
    }

    public async Task<IEnumerable<ProdutoResponse>> ObterTodosAsync(CancellationToken cancellationToken = default)
    {
        var produtos = await _produtoRepository.ObterTodosAsync(cancellationToken);
        return produtos.Select(MapToResponse);
    }

    public async Task<ProdutoResponse> AtualizarAsync(Guid id, AtualizarProdutoRequest request, CancellationToken cancellationToken = default)
    {
        var produto = await _produtoRepository.ObterPorIdAsync(id, cancellationToken)
            ?? throw new EntidadeNaoEncontradaException("Produto", id);

        produto.Atualizar(
            request.NomeProduto,
            request.Preco,
            request.Quantidade,
            request.Valor,
            request.Descricao
        );

        _produtoRepository.Atualizar(produto);
        await _unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(produto);
    }

    public async Task<bool> DeletarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var produto = await _produtoRepository.ObterPorIdAsync(id, cancellationToken);
        if (produto is null) return false;

        _produtoRepository.Remover(produto);
        await _unitOfWork.CommitAsync(cancellationToken);
        return true;
    }

    private static ProdutoResponse MapToResponse(Produto produto) => new(
        produto.Id,
        produto.NomeProduto,
        produto.Preco.Valor,
        produto.Quantidade.Valor,
        produto.Valor.Valor,
        produto.Descricao,
        produto.CriadoEm,
        produto.AtualizadoEm
    );
}
