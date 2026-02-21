using FastEndpoints;
using MinimalApi.Application.DTOs.Products;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Products;

public class ListProductsEndpoint : EndpointWithoutRequest<IEnumerable<ProductResponse>>
{
    private readonly IProductService _productService;

    public ListProductsEndpoint(IProductService productService)
    {
        _productService = productService;
    }

    public override void Configure()
    {
        Get("/api/products");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "List all products";
            s.Description = "Returns the complete list of products";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var response = await _productService.GetAllAsync(ct);
        await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
    }
}
