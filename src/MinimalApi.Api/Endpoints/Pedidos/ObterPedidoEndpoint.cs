using FastEndpoints;
using MinimalApi.Application.DTOs.Pedidos;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Pedidos;

public class ObterPedidoRequest
{
    public Guid Id { get; set; }
}

public class ObterPedidoEndpoint : Endpoint<ObterPedidoRequest, PedidoResponse>
{
    private readonly IPedidoService _pedidoService;

    public ObterPedidoEndpoint(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    public override void Configure()
    {
        Get("api/pedidos/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get order by ID";
            s.Description = "Returns a specific order with its items";
        });
    }

    public override async Task HandleAsync(ObterPedidoRequest req, CancellationToken ct)
    {
        var response = await _pedidoService.GetByIdAsync(req.Id, ct);

        if (response is null)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
            return;
        }

        await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
    }
}
