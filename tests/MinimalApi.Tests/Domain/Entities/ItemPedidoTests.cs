using FluentAssertions;
using MinimalApi.Domain.Entities;

namespace MinimalApi.Tests.Domain.Entities;

public class ItemPedidoTests
{
    private static Produto CriarProduto(decimal preco = 100m)
        => Produto.Criar("Produto Teste", preco, 10, preco);

    private static Pedido CriarPedido()
        => Pedido.Criar(DateTime.Now, "Cliente Teste");

    [Fact]
    public void AdicionarItem_DeveCriarItemComDadosCorretos()
    {
        var pedido = CriarPedido();
        var produto = CriarProduto(250m);

        pedido.AdicionarItem(produto, 3);

        var item = pedido.Itens.First();
        item.PedidoId.Should().Be(pedido.Id);
        item.ProdutoId.Should().Be(produto.Id);
        item.Quantidade.Should().Be(3);
    }

    [Fact]
    public void AdicionarItem_DeveCapturarPrecoUnitarioDoProduto()
    {
        var pedido = CriarPedido();
        var produto = CriarProduto(199.99m);

        pedido.AdicionarItem(produto, 1);

        var item = pedido.Itens.First();
        item.PrecoUnitario.Valor.Should().Be(199.99m);
    }

    [Fact]
    public void AdicionarItem_AtualizarQuantidade_ComValorPositivo_DeveAtualizar()
    {
        var pedido = CriarPedido();
        var produto = CriarProduto();
        pedido.AdicionarItem(produto, 2);
        pedido.AdicionarItem(produto, 3); // atualiza para 5

        var item = pedido.Itens.First();
        item.Quantidade.Should().Be(5);
    }

    [Fact]
    public void ValorTotal_DeveCalcularPrecoVezesQuantidade()
    {
        var pedido = CriarPedido();
        var produto = CriarProduto(50m);

        pedido.AdicionarItem(produto, 4);

        var item = pedido.Itens.First();
        item.ValorTotal.Valor.Should().Be(200m);
    }
}
