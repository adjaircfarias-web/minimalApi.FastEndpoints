using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Domain.Entities;

public class Pedido : Entity
{
    public DateTime OrderDate { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;

    private readonly List<ItemPedido> _itens = new();
    public IReadOnlyCollection<ItemPedido> Items => _itens.AsReadOnly();

    public Money TotalAmount => CalculateTotalAmount();

    private Pedido() { }

    public static Pedido Create(DateTime orderDate, string customerName)
    {
        return new Pedido
        {
            OrderDate = orderDate,
            CustomerName = customerName ?? throw new ArgumentNullException(nameof(customerName))
        };
    }

    public void AddItem(Produto produto, int quantity)
    {
        if (produto is null)
            throw new ArgumentNullException(nameof(produto));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        var existingItem = _itens.FirstOrDefault(i => i.ProdutoId == produto.Id);

        if (existingItem is not null)
        {
            existingItem.UpdateQuantity(existingItem.Quantidade + quantity);
        }
        else
        {
            var item = ItemPedido.Create(this, produto, quantity);
            _itens.Add(item);
        }
    }

    public void RemoveItem(Guid produtoId)
    {
        var item = _itens.FirstOrDefault(i => i.ProdutoId == produtoId);
        if (item is not null)
            _itens.Remove(item);
    }

    public void Update(DateTime orderDate, string customerName)
    {
        OrderDate = orderDate;
        CustomerName = customerName ?? throw new ArgumentNullException(nameof(customerName));
        UpdatedAt = DateTime.UtcNow;
    }

    private Money CalculateTotalAmount()
    {
        return _itens.Aggregate(Money.Zero, (total, item) => total + item.TotalAmount);
    }
}
