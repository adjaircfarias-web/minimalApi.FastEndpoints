using FastEndpoints;
using MinimalApi.Application.DTOs.Produtos;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Produtos;

public class ObterProdutoRequest
{
    public Guid Id { get; set; }
}

public class ObterProdutoEndpoint : Endpoint<ObterProdutoRequest, ProdutoResponse>
{
    private readonly IProdutoService _produtoService;

    public ObterProdutoEndpoint(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    public override void Configure()
    {
        Get("api/produtos/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Obter produto por ID";
            s.Description = "Retorna um produto especifico pelo seu ID";
        });
    }

    public override async Task HandleAsync(ObterProdutoRequest req, CancellationToken ct)
    {
        var response = await _produtoService.ObterPorIdAsync(req.Id, ct);

        if (response is null)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
            return;
        }

        await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
    }
}
