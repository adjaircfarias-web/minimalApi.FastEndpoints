namespace MinimalApi.Application.DTOs.Pedidos;

public record PedidoRequest(
    DateTime DataPedido,
    string NomeCliente,
    Guid ProdutoId,
    int QuantidadeProduto
);

public record AtualizarPedidoRequest(
    DateTime DataPedido,
    string NomeCliente
);

public record ItemPedidoRequest(
    Guid ProdutoId,
    int Quantidade
);

public record PedidoResponse(
    Guid Id,
    DateTime DataPedido,
    string NomeCliente,
    List<ItemPedidoResponse> Itens,
    decimal ValorTotal,
    DateTime CriadoEm
);

public record ItemPedidoResponse(
    Guid ProdutoId,
    string NomeProduto,
    int Quantidade,
    decimal PrecoUnitario,
    decimal ValorTotal
);

public record PedidoListagemResponse(
    Guid IdPedido,
    DateTime DataPedido,
    string NomeCliente,
    List<ProdutoPedidoResponse> Produtos,
    int QuantidadeTotal,
    decimal ValorTotalPedido
);

public record ProdutoPedidoResponse(
    string NomeProduto,
    int Quantidade,
    decimal ValorUnitario
);
