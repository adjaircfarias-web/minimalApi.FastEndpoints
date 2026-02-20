namespace MinimalApi.Application.DTOs.Produtos;

public record ProdutoRequest(
    string ProductName,
    decimal Price,
    int Quantity,
    decimal Amount,
    string? Description
);

public record AtualizarProdutoRequest(
    string ProductName,
    decimal Price,
    int Quantity,
    decimal Amount,
    string? Description
);

public record ProdutoResponse(
    Guid Id,
    string ProductName,
    decimal Price,
    int Quantity,
    decimal Amount,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
