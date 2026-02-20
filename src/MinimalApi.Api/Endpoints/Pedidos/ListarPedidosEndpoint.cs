using FastEndpoints;
using MinimalApi.Application.DTOs.Common;
using MinimalApi.Application.DTOs.Pedidos;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Pedidos;

public class ListarPedidosRequest
{
    [QueryParam]
    public int Page { get; set; } = 1;

    [QueryParam]
    public int PageSize { get; set; } = 10;
}

public class ListarPedidosEndpoint : Endpoint<ListarPedidosRequest, PaginationResponse<PedidoListagemResponse>>
{
    private readonly IPedidoService _pedidoService;

    public ListarPedidosEndpoint(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    public override void Configure()
    {
        Get("api/pedidos");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "List orders with pagination";
            s.Description = "Returns paginated list of orders with details";
        });
    }

    public override async Task HandleAsync(ListarPedidosRequest req, CancellationToken ct)
    {
        var pagination = new PaginationRequest(req.Page, req.PageSize);
        var response = await _pedidoService.GetPaginatedAsync(pagination, ct);
        await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
    }
}
