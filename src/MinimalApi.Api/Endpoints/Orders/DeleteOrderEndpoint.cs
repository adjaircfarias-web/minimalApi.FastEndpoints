using FastEndpoints;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Orders;

public class DeleteOrderRequest
{
    public Guid Id { get; set; }
}

public class DeleteOrderEndpoint : Endpoint<DeleteOrderRequest>
{
    private readonly IOrderService _orderService;

    public DeleteOrderEndpoint(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public override void Configure()
    {
        Delete("/api/orders/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Delete order";
            s.Description = "Removes an order and restores product stock";
        });
    }

    public override async Task HandleAsync(DeleteOrderRequest req, CancellationToken ct)
    {
        var deleted = await _orderService.DeleteAsync(req.Id, ct);

        if (!deleted)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
            return;
        }

        await HttpContext.Response.SendNoContentAsync(ct);
    }
}
