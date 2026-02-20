using FastEndpoints;
using MinimalApi.Application.DTOs.Produtos;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Produtos;

public class CriarProdutoEndpoint : Endpoint<ProdutoRequest, ProdutoResponse>
{
    private readonly IProdutoService _produtoService;

    public CriarProdutoEndpoint(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    public override void Configure()
    {
        Post("api/produtos");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Create new product";
            s.Description = "Creates a new product in the system";
        });
    }

    public override async Task HandleAsync(ProdutoRequest req, CancellationToken ct)
    {
        var response = await _produtoService.CreateAsync(req, ct);
        await HttpContext.Response.SendCreatedAtAsync<ObterProdutoEndpoint>(
            new { id = response.Id },
            response,
            cancellation: ct);
    }
}
