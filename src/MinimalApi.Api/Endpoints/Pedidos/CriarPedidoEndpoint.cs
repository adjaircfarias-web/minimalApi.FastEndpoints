using FastEndpoints;
using MinimalApi.Application.DTOs.Pedidos;
using MinimalApi.Application.Interfaces;
using MinimalApi.Domain.Exceptions;

namespace MinimalApi.Api.Endpoints.Pedidos;

public class CriarPedidoEndpoint : Endpoint<PedidoRequest, PedidoResponse>
{
    private readonly IPedidoService _pedidoService;

    public CriarPedidoEndpoint(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    public override void Configure()
    {
        Post("api/pedidos");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Create new order";
            s.Description = "Creates a new order validating available stock";
        });
    }

    public override async Task HandleAsync(PedidoRequest req, CancellationToken ct)
    {
        try
        {
            var response = await _pedidoService.CreateAsync(req, ct);
            await HttpContext.Response.SendCreatedAtAsync<ObterPedidoEndpoint>(
                new { id = response.Id },
                response,
                cancellation: ct);
        }
        catch (InsufficientStockException ex)
        {
            await HttpContext.Response.SendAsync(
                new { statusCode = 400, message = ex.Message },
                400,
                cancellation: ct);
        }
        catch (EntityNotFoundException ex)
        {
            await HttpContext.Response.SendAsync(
                new { statusCode = 404, message = ex.Message },
                404,
                cancellation: ct);
        }
    }
}
