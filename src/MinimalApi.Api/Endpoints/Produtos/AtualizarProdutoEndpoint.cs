using FastEndpoints;
using MinimalApi.Application.DTOs.Produtos;
using MinimalApi.Application.Interfaces;
using MinimalApi.Domain.Exceptions;

namespace MinimalApi.Api.Endpoints.Produtos;

public class AtualizarProdutoEndpointRequest
{
    public Guid Id { get; set; }
    public string NomeProduto { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }
    public decimal Valor { get; set; }
    public string? Descricao { get; set; }
}

public class AtualizarProdutoEndpoint : Endpoint<AtualizarProdutoEndpointRequest, ProdutoResponse>
{
    private readonly IProdutoService _produtoService;

    public AtualizarProdutoEndpoint(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    public override void Configure()
    {
        Put("api/produtos/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Atualizar produto";
            s.Description = "Atualiza um produto existente";
        });
    }

    public override async Task HandleAsync(AtualizarProdutoEndpointRequest req, CancellationToken ct)
    {
        try
        {
            var dto = new AtualizarProdutoRequest(
                req.NomeProduto,
                req.Preco,
                req.Quantidade,
                req.Valor,
                req.Descricao
            );

            var response = await _produtoService.AtualizarAsync(req.Id, dto, ct);
            await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
        }
        catch (EntidadeNaoEncontradaException)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
        }
    }
}
