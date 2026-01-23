using FastEndpoints;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Produtos;

public class DeletarProdutoRequest
{
    public Guid Id { get; set; }
}

public class DeletarProdutoEndpoint : Endpoint<DeletarProdutoRequest>
{
    private readonly IProdutoService _produtoService;

    public DeletarProdutoEndpoint(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    public override void Configure()
    {
        Delete("api/produtos/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Deletar produto";
            s.Description = "Remove um produto do sistema";
        });
    }

    public override async Task HandleAsync(DeletarProdutoRequest req, CancellationToken ct)
    {
        var deleted = await _produtoService.DeletarAsync(req.Id, ct);

        if (!deleted)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
            return;
        }

        await HttpContext.Response.SendNoContentAsync(ct);
    }
}
