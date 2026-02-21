using FastEndpoints;
using MinimalApi.Application.DTOs.Orders;
using MinimalApi.Application.Interfaces;
using MinimalApi.Domain.Exceptions;

namespace MinimalApi.Api.Endpoints.Orders;

public class CreateOrderEndpoint : Endpoint<OrderRequest, OrderResponse>
{
    private readonly IOrderService _orderService;

    public CreateOrderEndpoint(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public override void Configure()
    {
        Post("/api/orders");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Create new order";
            s.Description = "Creates a new order validating available stock";
        });
    }

    public override async Task HandleAsync(OrderRequest req, CancellationToken ct)
    {
        try
        {
            var response = await _orderService.CreateAsync(req, ct);
            await HttpContext.Response.SendCreatedAtAsync<GetOrderEndpoint>(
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
