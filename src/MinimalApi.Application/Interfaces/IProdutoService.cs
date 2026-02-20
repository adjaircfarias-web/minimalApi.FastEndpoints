using MinimalApi.Application.DTOs.Produtos;

namespace MinimalApi.Application.Interfaces;

public interface IProdutoService
{
    Task<ProdutoResponse> CreateAsync(ProdutoRequest request, CancellationToken cancellationToken = default);
    Task<ProdutoResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProdutoResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ProdutoResponse> UpdateAsync(Guid id, AtualizarProdutoRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
