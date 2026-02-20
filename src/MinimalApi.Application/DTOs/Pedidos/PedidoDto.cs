namespace MinimalApi.Application.DTOs.Pedidos;

public record PedidoRequest(
    DateTime OrderDate,
    string CustomerName,
    Guid ProductId,
    int ProductQuantity
);

public record AtualizarPedidoRequest(
    DateTime OrderDate,
    string CustomerName
);

public record ItemPedidoRequest(
    Guid ProductId,
    int Quantity
);

public record PedidoResponse(
    Guid Id,
    DateTime OrderDate,
    string CustomerName,
    List<ItemPedidoResponse> Items,
    decimal TotalAmount,
    DateTime CreatedAt
);

public record ItemPedidoResponse(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalAmount
);

public record PedidoListagemResponse(
    Guid OrderId,
    DateTime OrderDate,
    string CustomerName,
    List<ProdutoPedidoResponse> Products,
    int TotalQuantity,
    decimal TotalOrderAmount
);

public record ProdutoPedidoResponse(
    string ProductName,
    int Quantity,
    decimal UnitPrice
);
