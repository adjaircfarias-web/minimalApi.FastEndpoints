using FastEndpoints;
using MinimalApi.Application.Interfaces;

namespace MinimalApi.Api.Endpoints.Products;

public class DeleteProductRequest
{
    public Guid Id { get; set; }
}

public class DeleteProductEndpoint : Endpoint<DeleteProductRequest>
{
    private readonly IProductService _productService;

    public DeleteProductEndpoint(IProductService productService)
    {
        _productService = productService;
    }

    public override void Configure()
    {
        Delete("/api/products/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Delete product";
            s.Description = "Removes a product from the system";
        });
    }

    public override async Task HandleAsync(DeleteProductRequest req, CancellationToken ct)
    {
        var deleted = await _productService.DeleteAsync(req.Id, ct);

        if (!deleted)
        {
            await HttpContext.Response.SendNotFoundAsync(ct);
            return;
        }

        await HttpContext.Response.SendNoContentAsync(ct);
    }
}
