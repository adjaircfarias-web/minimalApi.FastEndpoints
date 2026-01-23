using FluentAssertions;
using MinimalApi.Domain.Entities;

namespace MinimalApi.Tests.Domain.Entities;

public class PedidoTests
{
    private static Produto CriarProduto(string nome = "Notebook", decimal preco = 3500m, int qtd = 10)
        => Produto.Criar(nome, preco, qtd, preco);

    [Fact]
    public void Criar_ComDadosValidos_DeveCriarPedido()
    {
        var data = new DateTime(2026, 1, 23);

        var pedido = Pedido.Criar(data, "Joao Silva");

        pedido.DataPedido.Should().Be(data);
        pedido.NomeCliente.Should().Be("Joao Silva");
        pedido.Itens.Should().BeEmpty();
        pedido.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Criar_ComClienteNulo_DeveLancarArgumentNullException()
    {
        var act = () => Pedido.Criar(DateTime.Now, null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AdicionarItem_ComProdutoValido_DeveAdicionarItem()
    {
        var pedido = Pedido.Criar(DateTime.Now, "Cliente");
        var produto = CriarProduto();

        pedido.AdicionarItem(produto, 2);

        pedido.Itens.Should().HaveCount(1);
        pedido.Itens.First().Quantidade.Should().Be(2);
        pedido.Itens.First().ProdutoId.Should().Be(produto.Id);
    }

    [Fact]
    public void AdicionarItem_ComProdutoExistente_DeveAtualizarQuantidade()
    {
        var pedido = Pedido.Criar(DateTime.Now, "Cliente");
        var produto = CriarProduto();

        pedido.AdicionarItem(produto, 2);
        pedido.AdicionarItem(produto, 3);

        pedido.Itens.Should().HaveCount(1);
        pedido.Itens.First().Quantidade.Should().Be(5);
    }

    [Fact]
    public void AdicionarItem_ComProdutoNulo_DeveLancarArgumentNullException()
    {
        var pedido = Pedido.Criar(DateTime.Now, "Cliente");

        var act = () => pedido.AdicionarItem(null!, 2);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AdicionarItem_ComQuantidadeZero_DeveLancarArgumentException()
    {
        var pedido = Pedido.Criar(DateTime.Now, "Cliente");
        var produto = CriarProduto();

        var act = () => pedido.AdicionarItem(produto, 0);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*maior que zero*");
    }

    [Fact]
    public void RemoverItem_ComProdutoExistente_DeveRemoverItem()
    {
        var pedido = Pedido.Criar(DateTime.Now, "Cliente");
        var produto = CriarProduto();
        pedido.AdicionarItem(produto, 2);

        pedido.RemoverItem(produto.Id);

        pedido.Itens.Should().BeEmpty();
    }

    [Fact]
    public void RemoverItem_ComProdutoInexistente_NaoDeveLancarException()
    {
        var pedido = Pedido.Criar(DateTime.Now, "Cliente");

        var act = () => pedido.RemoverItem(Guid.NewGuid());

        act.Should().NotThrow();
    }

    [Fact]
    public void Atualizar_DeveAtualizarDadosETimestamp()
    {
        var pedido = Pedido.Criar(DateTime.Now, "Cliente Original");
        var novaData = new DateTime(2026, 6, 15);

        pedido.Atualizar(novaData, "Novo Cliente");

        pedido.DataPedido.Should().Be(novaData);
        pedido.NomeCliente.Should().Be("Novo Cliente");
        pedido.AtualizadoEm.Should().NotBeNull();
    }

    [Fact]
    public void ValorTotal_DeveCalcularSomaDosItens()
    {
        var pedido = Pedido.Criar(DateTime.Now, "Cliente");
        var produto1 = Produto.Criar("Produto A", 100m, 10, 100m);
        var produto2 = Produto.Criar("Produto B", 50m, 10, 50m);

        pedido.AdicionarItem(produto1, 2); // 200
        pedido.AdicionarItem(produto2, 3); // 150

        pedido.ValorTotal.Valor.Should().Be(350m);
    }
}
