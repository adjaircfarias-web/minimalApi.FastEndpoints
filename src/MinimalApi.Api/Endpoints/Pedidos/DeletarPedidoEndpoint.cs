using FastEndpoints;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Pedidos;

public class DeletarPedidoRequest
{
    public Guid Id { get; set; }
}

public class DeletarPedidoEndpoint : Endpoint<DeletarPedidoRequest>
{
    private readonly IPedidoService _pedidoService;

    public DeletarPedidoEndpoint(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    public override void Configure()
    {
        Delete("api/pedidos/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Deletar pedido";
            s.Description = "Remove um pedido e restaura o estoque dos produtos";
        });
    }

    public override async Task HandleAsync(DeletarPedidoRequest req, CancellationToken ct)
    {
        var deleted = await _pedidoService.DeletarAsync(req.Id, ct);

        if (!deleted)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
            return;
        }

        await HttpContext.Response.SendNoContentAsync(ct);
    }
}
