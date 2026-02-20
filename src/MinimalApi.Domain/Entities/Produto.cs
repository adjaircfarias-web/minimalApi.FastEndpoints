using MinimalApi.Domain.Exceptions;
using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Domain.Entities;

public class Produto : Entity
{
    public string ProductName { get; private set; } = string.Empty;
    public Money Price { get; private set; } = Money.Zero;
    public Quantity Stock { get; private set; } = Quantity.Zero;
    public Money Amount { get; private set; } = Money.Zero;
    public string? Description { get; private set; }

    private readonly List<ItemPedido> _orderItems = new();
    public IReadOnlyCollection<ItemPedido> OrderItems => _orderItems.AsReadOnly();

    private Produto() { }

    public static Produto Create(
        string productName,
        decimal price,
        int stock,
        decimal amount,
        string? description = null)
    {
        return new Produto
        {
            ProductName = productName ?? throw new ArgumentNullException(nameof(productName)),
            Price = Money.Create(price),
            Stock = Quantity.Create(stock),
            Amount = Money.Create(amount),
            Description = description
        };
    }

    public void Update(
        string productName,
        decimal price,
        int stock,
        decimal amount,
        string? description)
    {
        ProductName = productName ?? throw new ArgumentNullException(nameof(productName));
        Price = Money.Create(price);
        Stock = Quantity.Create(stock);
        Amount = Money.Create(amount);
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ReduceStock(int quantity)
    {
        if (!Stock.HasEnoughStock(quantity))
            throw new InsufficientStockException(ProductName, Stock.Value, quantity);

        Stock = Stock.Subtract(quantity);
        UpdatedAt = DateTime.UtcNow;
    }

    public void IncreaseStock(int quantity)
    {
        Stock = Stock.Add(quantity);
        UpdatedAt = DateTime.UtcNow;
    }
}
