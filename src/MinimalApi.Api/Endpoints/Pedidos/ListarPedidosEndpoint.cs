using FastEndpoints;
using MinimalApi.Application.DTOs.Common;
using MinimalApi.Application.DTOs.Pedidos;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Pedidos;

public class ListarPedidosRequest
{
    [QueryParam]
    public int Pagina { get; set; } = 1;

    [QueryParam]
    public int TamanhoPagina { get; set; } = 10;
}

public class ListarPedidosEndpoint : Endpoint<ListarPedidosRequest, PaginacaoResponse<PedidoListagemResponse>>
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
            s.Summary = "Listar pedidos com paginacao";
            s.Description = "Retorna lista paginada de pedidos com detalhes";
        });
    }

    public override async Task HandleAsync(ListarPedidosRequest req, CancellationToken ct)
    {
        var paginacao = new PaginacaoRequest(req.Pagina, req.TamanhoPagina);
        var response = await _pedidoService.ListarPaginadoAsync(paginacao, ct);
        await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
    }
}
