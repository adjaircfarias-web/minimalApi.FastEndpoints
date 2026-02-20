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
            s.Summary = "List all products";
            s.Description = "Returns the complete list of products";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var response = await _produtoService.GetAllAsync(ct);
        await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
    }
}
