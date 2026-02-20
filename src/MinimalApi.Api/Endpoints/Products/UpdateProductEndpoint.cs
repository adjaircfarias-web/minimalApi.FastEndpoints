using FastEndpoints;
using MinimalApi.Application.DTOs.Products;
using MinimalApi.Application.Interfaces;
using MinimalApi.Domain.Exceptions;

namespace MinimalApi.Api.Endpoints.Products;

public class UpdateProductRequest
{
    public Guid Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}

public class UpdateProductEndpoint : Endpoint<UpdateProductRequest, ProductResponse>
{
    private readonly IProductService _productService;

    public UpdateProductEndpoint(IProductService productService)
    {
        _productService = productService;
    }

    public override void Configure()
    {
        Put("/api/products/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Update product";
            s.Description = "Updates an existing product";
        });
    }

    public override async Task HandleAsync(UpdateProductRequest req, CancellationToken ct)
    {
        try
        {
            var dto = new Application.DTOs.Products.UpdateProductRequest(
                req.ProductName,
                req.Price,
                req.Quantity,
                req.Amount,
                req.Description
            );

            var response = await _productService.UpdateAsync(req.Id, dto, ct);
            await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
        }
        catch (EntityNotFoundException)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
        }
    }
}
