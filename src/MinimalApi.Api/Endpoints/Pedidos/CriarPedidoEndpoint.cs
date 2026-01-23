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
            s.Summary = "Criar novo pedido";
            s.Description = "Cria um novo pedido validando estoque disponivel";
        });
    }

    public override async Task HandleAsync(PedidoRequest req, CancellationToken ct)
    {
        try
        {
            var response = await _pedidoService.CriarAsync(req, ct);
            await HttpContext.Response.SendCreatedAtAsync<ObterPedidoEndpoint>(
                new { id = response.Id },
                response,
                cancellation: ct);
        }
        catch (EstoqueInsuficienteException ex)
        {
            await HttpContext.Response.SendAsync(
                new { statusCode = 400, message = ex.Message },
                400,
                cancellation: ct);
        }
        catch (EntidadeNaoEncontradaException ex)
        {
            await HttpContext.Response.SendAsync(
                new { statusCode = 404, message = ex.Message },
                404,
                cancellation: ct);
        }
    }
}
