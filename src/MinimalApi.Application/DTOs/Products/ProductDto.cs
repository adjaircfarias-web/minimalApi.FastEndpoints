namespace MinimalApi.Application.DTOs.Products;

public record ProductRequest(
    string ProductName,
    decimal Price,
    int Quantity,
    decimal Amount,
    string? Description
);

public record UpdateProductRequest(
    string ProductName,
    decimal Price,
    int Quantity,
    decimal Amount,
    string? Description
);

public record ProductResponse(
    Guid Id,
    string ProductName,
    decimal Price,
    int Quantity,
    decimal Amount,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
