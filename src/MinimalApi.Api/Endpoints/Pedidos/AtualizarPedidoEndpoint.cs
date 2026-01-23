using FastEndpoints;
using MinimalApi.Application.DTOs.Pedidos;
using MinimalApi.Application.Interfaces;
using MinimalApi.Domain.Exceptions;

namespace MinimalApi.Api.Endpoints.Pedidos;

public class AtualizarPedidoEndpointRequest
{
    public Guid Id { get; set; }
    public DateTime DataPedido { get; set; }
    public string NomeCliente { get; set; } = string.Empty;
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
            s.Summary = "Atualizar pedido";
            s.Description = "Atualiza dados de um pedido existente";
        });
    }

    public override async Task HandleAsync(AtualizarPedidoEndpointRequest req, CancellationToken ct)
    {
        try
        {
            var dto = new AtualizarPedidoRequest(req.DataPedido, req.NomeCliente);
            var response = await _pedidoService.AtualizarAsync(req.Id, dto, ct);
            await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
        }
        catch (EntidadeNaoEncontradaException)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
        }
    }
}
