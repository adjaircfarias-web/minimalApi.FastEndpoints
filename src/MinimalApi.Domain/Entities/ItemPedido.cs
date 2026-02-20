using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Domain.Entities;

public class ItemPedido : Entity
{
    public Guid PedidoId { get; private set; }
    public Pedido Pedido { get; private set; } = null!;

    public Guid ProdutoId { get; private set; }
    public Produto Produto { get; private set; } = null!;

    public int Quantidade { get; private set; }
    public Money UnitPrice { get; private set; } = Money.Zero;
    public Money TotalAmount => UnitPrice * Quantidade;

    private ItemPedido() { }

    internal static ItemPedido Create(Pedido pedido, Produto produto, int quantidade)
    {
        return new ItemPedido
        {
            PedidoId = pedido.Id,
            Pedido = pedido,
            ProdutoId = produto.Id,
            Produto = produto,
            Quantidade = quantidade,
            UnitPrice = produto.Price
        };
    }

    internal void UpdateQuantity(int novaQuantidade)
    {
        if (novaQuantidade <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(novaQuantidade));

        Quantidade = novaQuantidade;
    }
}
