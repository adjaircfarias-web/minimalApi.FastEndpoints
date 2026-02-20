using FastEndpoints;
using MinimalApi.Application.DTOs.Orders;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Orders;

public class GetOrderRequest
{
    public Guid Id { get; set; }
}

public class GetOrderEndpoint : Endpoint<GetOrderRequest, OrderResponse>
{
    private readonly IOrderService _orderService;

    public GetOrderEndpoint(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public override void Configure()
    {
        Get("/api/orders/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get order by ID";
            s.Description = "Returns a specific order with its items";
        });
    }

    public override async Task HandleAsync(GetOrderRequest req, CancellationToken ct)
    {
        var response = await _orderService.GetByIdAsync(req.Id, ct);

        if (response is null)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
            return;
        }

        await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
    }
}
