namespace MinimalApi.Application.DTOs.Produtos;

public record ProdutoRequest(
    string NomeProduto,
    decimal Preco,
    int Quantidade,
    decimal Valor,
    string? Descricao
);

public record AtualizarProdutoRequest(
    string NomeProduto,
    decimal Preco,
    int Quantidade,
    decimal Valor,
    string? Descricao
);

public record ProdutoResponse(
    Guid Id,
    string NomeProduto,
    decimal Preco,
    int Quantidade,
    decimal Valor,
    string? Descricao,
    DateTime CriadoEm,
    DateTime? AtualizadoEm
);
