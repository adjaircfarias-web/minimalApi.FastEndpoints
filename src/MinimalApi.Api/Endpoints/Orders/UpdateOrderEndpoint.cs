using FastEndpoints;
using MinimalApi.Application.DTOs.Orders;
using MinimalApi.Application.Interfaces;
using MinimalApi.Domain.Exceptions;

namespace MinimalApi.Api.Endpoints.Orders;

public class UpdateOrderRequest
{
    public Guid Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
}

public class UpdateOrderEndpoint : Endpoint<UpdateOrderRequest, OrderResponse>
{
    private readonly IOrderService _orderService;

    public UpdateOrderEndpoint(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public override void Configure()
    {
        Put("/api/orders/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Update order";
            s.Description = "Updates data of an existing order";
        });
    }

    public override async Task HandleAsync(UpdateOrderRequest req, CancellationToken ct)
    {
        try
        {
            var dto = new Application.DTOs.Orders.UpdateOrderRequest(req.OrderDate, req.CustomerName);
            var response = await _orderService.UpdateAsync(req.Id, dto, ct);
            await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
        }
        catch (EntityNotFoundException)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
        }
    }
}
