using MinimalApi.Application.DTOs.Produtos;

namespace MinimalApi.Application.Interfaces;

public interface IProdutoService
{
    Task<ProdutoResponse> CriarAsync(ProdutoRequest request, CancellationToken cancellationToken = default);
    Task<ProdutoResponse?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProdutoResponse>> ObterTodosAsync(CancellationToken cancellationToken = default);
    Task<ProdutoResponse> AtualizarAsync(Guid id, AtualizarProdutoRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeletarAsync(Guid id, CancellationToken cancellationToken = default);
}
