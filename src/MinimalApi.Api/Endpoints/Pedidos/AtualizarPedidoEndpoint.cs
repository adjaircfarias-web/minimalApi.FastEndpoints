using FastEndpoints;
using MinimalApi.Application.DTOs.Pedidos;
using MinimalApi.Application.Interfaces;
using MinimalApi.Domain.Exceptions;

namespace MinimalApi.Api.Endpoints.Pedidos;

public class AtualizarPedidoEndpointRequest
{
    public Guid Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
}

public class AtualizarPedidoEndpoint : Endpoint<AtualizarPedidoEndpointRequest, PedidoResponse>
{
    private readonly IPedidoService _pedidoService;

    public AtualizarPedidoEndpoint(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    public override void Configure()
    {
        Put("api/pedidos/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Update order";
            s.Description = "Updates data of an existing order";
        });
    }

    public override async Task HandleAsync(AtualizarPedidoEndpointRequest req, CancellationToken ct)
    {
        try
        {
            var dto = new AtualizarPedidoRequest(req.OrderDate, req.CustomerName);
            var response = await _pedidoService.UpdateAsync(req.Id, dto, ct);
            await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
        }
        catch (EntityNotFoundException)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
        }
    }
}
