using FastEndpoints;
using MinimalApi.Application.DTOs.Produtos;
using MinimalApi.Application.Interfaces;
using MinimalApi.Domain.Exceptions;

namespace MinimalApi.Api.Endpoints.Produtos;

public class AtualizarProdutoEndpointRequest
{
    public Guid Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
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
            s.Summary = "Update product";
            s.Description = "Updates an existing product";
        });
    }

    public override async Task HandleAsync(AtualizarProdutoEndpointRequest req, CancellationToken ct)
    {
        try
        {
            var dto = new AtualizarProdutoRequest(
                req.ProductName,
                req.Price,
                req.Quantity,
                req.Amount,
                req.Description
            );

            var response = await _produtoService.UpdateAsync(req.Id, dto, ct);
            await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
        }
        catch (EntityNotFoundException)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
        }
    }
}
