using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Domain.Entities;

public class OrderItem : Entity
{
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; } = null!;

    public Guid ProductId { get; private set; }
    public Product Product { get; private set; } = null!;

    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; } = Money.Zero;
    public Money TotalAmount => UnitPrice * Quantity;

    private OrderItem() { }

    internal static OrderItem Create(Order order, Product product, int quantity)
    {
        return new OrderItem
        {
            OrderId = order.Id,
            Order = order,
            ProductId = product.Id,
            Product = product,
            Quantity = quantity,
            UnitPrice = product.Price
        };
    }

    internal void UpdateQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(newQuantity));

        Quantity = newQuantity;
    }
}
