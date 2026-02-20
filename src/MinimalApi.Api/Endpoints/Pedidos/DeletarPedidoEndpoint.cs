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
            s.Summary = "Delete order";
            s.Description = "Removes an order and restores product stock";
        });
    }

    public override async Task HandleAsync(DeletarPedidoRequest req, CancellationToken ct)
    {
        var deleted = await _pedidoService.DeleteAsync(req.Id, ct);

        if (!deleted)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
            return;
        }

        await HttpContext.Response.SendNoContentAsync(ct);
    }
}
