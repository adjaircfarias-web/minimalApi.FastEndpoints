using FastEndpoints;
using MinimalApi.Application.DTOs.Products;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Products;

public class CreateProductEndpoint : Endpoint<ProductRequest, ProductResponse>
{
    private readonly IProductService _productService;

    public CreateProductEndpoint(IProductService productService)
    {
        _productService = productService;
    }

    public override void Configure()
    {
        Post("/api/products");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Create new product";
            s.Description = "Creates a new product in the system";
        });
    }

    public override async Task HandleAsync(ProductRequest req, CancellationToken ct)
    {
        var response = await _productService.CreateAsync(req, ct);
        await HttpContext.Response.SendCreatedAtAsync<GetProductEndpoint>(
            new { id = response.Id },
            response,
            cancellation: ct);
    }
}
