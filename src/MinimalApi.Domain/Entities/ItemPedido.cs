using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Domain.Entities;

public class ItemPedido : Entity
{
    public Guid PedidoId { get; private set; }
    public Pedido Pedido { get; private set; } = null!;

    public Guid ProdutoId { get; private set; }
    public Produto Produto { get; private set; } = null!;

    public int Quantidade { get; private set; }
    public Dinheiro PrecoUnitario { get; private set; } = Dinheiro.Zero;
    public Dinheiro ValorTotal => PrecoUnitario * Quantidade;

    private ItemPedido() { }

    internal static ItemPedido Criar(Pedido pedido, Produto produto, int quantidade)
    {
        return new ItemPedido
        {
            PedidoId = pedido.Id,
            Pedido = pedido,
            ProdutoId = produto.Id,
            Produto = produto,
            Quantidade = quantidade,
            PrecoUnitario = produto.Preco
        };
    }

    internal void AtualizarQuantidade(int novaQuantidade)
    {
        if (novaQuantidade <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero.", nameof(novaQuantidade));

        Quantidade = novaQuantidade;
    }
}
