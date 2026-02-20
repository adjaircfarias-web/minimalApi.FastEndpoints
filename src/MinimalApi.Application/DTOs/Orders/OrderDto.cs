namespace MinimalApi.Application.DTOs.Orders;

public record OrderRequest(
    DateTime OrderDate,
    string CustomerName,
    Guid ProductId,
    int ProductQuantity
);

public record UpdateOrderRequest(
    DateTime OrderDate,
    string CustomerName
);

public record ItemOrderRequest(
    Guid ProductId,
    int Quantity
);

public record OrderResponse(
    Guid Id,
    DateTime OrderDate,
    string CustomerName,
    List<ItemOrderResponse> Items,
    decimal TotalAmount,
    DateTime CreatedAt
);

public record ItemOrderResponse(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalAmount
);

public record OrderListResponse(
    Guid OrderId,
    DateTime OrderDate,
    string CustomerName,
    List<ProductOrderResponse> Products,
    int TotalQuantity,
    decimal TotalOrderAmount
);

public record ProductOrderResponse(
    string ProductName,
    int Quantity,
    decimal UnitPrice
);
