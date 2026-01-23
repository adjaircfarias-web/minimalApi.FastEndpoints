using MinimalApi.Domain.Exceptions;
using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Domain.Entities;

public class Produto : Entity
{
    public string NomeProduto { get; private set; } = string.Empty;
    public Dinheiro Preco { get; private set; } = Dinheiro.Zero;
    public Quantidade Quantidade { get; private set; } = Quantidade.Zero;
    public Dinheiro Valor { get; private set; } = Dinheiro.Zero;
    public string? Descricao { get; private set; }

    private readonly List<ItemPedido> _itensPedido = new();
    public IReadOnlyCollection<ItemPedido> ItensPedido => _itensPedido.AsReadOnly();

    private Produto() { }

    public static Produto Criar(
        string nomeProduto,
        decimal preco,
        int quantidade,
        decimal valor,
        string? descricao = null)
    {
        return new Produto
        {
            NomeProduto = nomeProduto ?? throw new ArgumentNullException(nameof(nomeProduto)),
            Preco = Dinheiro.Criar(preco),
            Quantidade = Quantidade.Criar(quantidade),
            Valor = Dinheiro.Criar(valor),
            Descricao = descricao
        };
    }

    public void Atualizar(
        string nomeProduto,
        decimal preco,
        int quantidade,
        decimal valor,
        string? descricao)
    {
        NomeProduto = nomeProduto ?? throw new ArgumentNullException(nameof(nomeProduto));
        Preco = Dinheiro.Criar(preco);
        Quantidade = Quantidade.Criar(quantidade);
        Valor = Dinheiro.Criar(valor);
        Descricao = descricao;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void ReduzirEstoque(int quantidade)
    {
        if (!Quantidade.TemEstoqueSuficiente(quantidade))
            throw new EstoqueInsuficienteException(NomeProduto, Quantidade.Valor, quantidade);

        Quantidade = Quantidade.Subtrair(quantidade);
        AtualizadoEm = DateTime.UtcNow;
    }

    public void AumentarEstoque(int quantidade)
    {
        Quantidade = Quantidade.Adicionar(quantidade);
        AtualizadoEm = DateTime.UtcNow;
    }
}
