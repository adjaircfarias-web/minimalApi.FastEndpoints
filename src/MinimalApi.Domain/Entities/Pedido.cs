using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Domain.Entities;

public class Pedido : Entity
{
    public DateTime DataPedido { get; private set; }
    public string NomeCliente { get; private set; } = string.Empty;

    private readonly List<ItemPedido> _itens = new();
    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();

    public Dinheiro ValorTotal => CalcularValorTotal();

    private Pedido() { }

    public static Pedido Criar(DateTime dataPedido, string nomeCliente)
    {
        return new Pedido
        {
            DataPedido = dataPedido,
            NomeCliente = nomeCliente ?? throw new ArgumentNullException(nameof(nomeCliente))
        };
    }

    public void AdicionarItem(Produto produto, int quantidade)
    {
        if (produto is null)
            throw new ArgumentNullException(nameof(produto));

        if (quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero.", nameof(quantidade));

        var itemExistente = _itens.FirstOrDefault(i => i.ProdutoId == produto.Id);

        if (itemExistente is not null)
        {
            itemExistente.AtualizarQuantidade(itemExistente.Quantidade + quantidade);
        }
        else
        {
            var item = ItemPedido.Criar(this, produto, quantidade);
            _itens.Add(item);
        }
    }

    public void RemoverItem(Guid produtoId)
    {
        var item = _itens.FirstOrDefault(i => i.ProdutoId == produtoId);
        if (item is not null)
            _itens.Remove(item);
    }

    public void Atualizar(DateTime dataPedido, string nomeCliente)
    {
        DataPedido = dataPedido;
        NomeCliente = nomeCliente ?? throw new ArgumentNullException(nameof(nomeCliente));
        AtualizadoEm = DateTime.UtcNow;
    }

    private Dinheiro CalcularValorTotal()
    {
        return _itens.Aggregate(Dinheiro.Zero, (total, item) => total + item.ValorTotal);
    }
}
