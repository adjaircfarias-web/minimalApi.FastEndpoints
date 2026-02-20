using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Domain.Entities;

public class ItemPedido : Entity
{
    public Guid PedidoId { get; private set; }
    public Pedido Pedido { get; private set; } = null!;

    public Guid ProdutoId { get; private set; }
    public Produto Produto { get; private set; } = null!;

    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; } = Money.Zero;
    public Money TotalAmount => UnitPrice * Quantity;

    private ItemPedido() { }

    internal static ItemPedido Create(Pedido pedido, Produto produto, int quantity)
    {
        return new ItemPedido
        {
            PedidoId = pedido.Id,
            Pedido = pedido,
            ProdutoId = produto.Id,
            Produto = produto,
            Quantity = quantity,
            UnitPrice = produto.Price
        };
    }

    internal void UpdateQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(newQuantity));

        Quantity = newQuantity;
    }
}
