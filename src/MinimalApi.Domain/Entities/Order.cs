using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Domain.Entities;

public class Order : Entity
{
    public DateTime OrderDate { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public Money TotalAmount => CalculateTotalAmount();

    private Order() { }

    public static Order Create(DateTime orderDate, string customerName)
    {
        return new Order
        {
            OrderDate = orderDate,
            CustomerName = customerName ?? throw new ArgumentNullException(nameof(customerName))
        };
    }

    public void AddItem(Product product, int quantity)
    {
        if (product is null)
            throw new ArgumentNullException(nameof(product));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        var existingItem = _items.FirstOrDefault(i => i.ProductId == product.Id);

        if (existingItem is not null)
        {
            existingItem.UpdateQuantity(existingItem.Quantity + quantity);
        }
        else
        {
            var item = OrderItem.Create(this, product, quantity);
            _items.Add(item);
        }
    }

    public void RemoveItem(Guid productId)
    {
        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item is not null)
            _items.Remove(item);
    }

    public void Update(DateTime orderDate, string customerName)
    {
        OrderDate = orderDate;
        CustomerName = customerName ?? throw new ArgumentNullException(nameof(customerName));
        UpdatedAt = DateTime.UtcNow;
    }

    private Money CalculateTotalAmount()
    {
        return _items.Aggregate(Money.Zero, (total, item) => total + item.TotalAmount);
    }
}
