using FastEndpoints;
using MinimalApi.Application.DTOs.Products;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Products;

public class GetProductRequest
{
    public Guid Id { get; set; }
}

public class GetProductEndpoint : Endpoint<GetProductRequest, ProductResponse>
{
    private readonly IProductService _productService;

    public GetProductEndpoint(IProductService productService)
    {
        _productService = productService;
    }

    public override void Configure()
    {
        Get("/api/products/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get product by ID";
            s.Description = "Returns a specific product by its ID";
        });
    }

    public override async Task HandleAsync(GetProductRequest req, CancellationToken ct) {
        var response = await _productService.GetByIdAsync(req.Id, ct);

        if (response is null)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
            return;
        }

        await HttpContext.Response.SendAsync(response, 200, cancellation: ct);
    }
}
