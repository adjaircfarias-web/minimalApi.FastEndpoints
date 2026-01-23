using FastEndpoints;
using MinimalApi.Application.DTOs.Produtos;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Produtos;

public class ListarProdutosEndpoint : EndpointWithoutRequest<IEnumerable<ProdutoResponse>>
{
    private readonly IProdutoService _produtoService;

    public ListarProdutosEndpoint(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    public override void Configure()
    {
        Get("api/produtos");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Listar todos os produtos";
            s.Description = "Retorna a lista completa de produtos";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var response = await _produtoService.ObterTodosAsync(ct);
        await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
    }
}
