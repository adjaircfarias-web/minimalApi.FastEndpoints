using FastEndpoints;
using MinimalApi.Application.DTOs.Common;
using MinimalApi.Application.DTOs.Orders;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Orders;

public class ListOrdersRequest
{
    [QueryParam]
    public int Page { get; set; } = 1;

    [QueryParam]
    public int PageSize { get; set; } = 10;
}

public class ListOrdersEndpoint : Endpoint<ListOrdersRequest, PaginationResponse<OrderListResponse>>
{
    private readonly IOrderService _orderService;

    public ListOrdersEndpoint(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public override void Configure()
    {
        Get("/api/orders");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "List orders with pagination";
            s.Description = "Returns paginated list of orders with details";
        });
    }

    public override async Task HandleAsync(ListOrdersRequest req, CancellationToken ct)
    {
        var pagination = new PaginationRequest(req.Page, req.PageSize);
        var response = await _orderService.GetPaginatedAsync(pagination, ct);
        await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
    }
}
