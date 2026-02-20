using FluentAssertions;
using MinimalApi.Domain.Entities;

namespace MinimalApi.Tests.Domain.Entities;

public class ItemPedidoTests
{
    private static Produto CreateProduct(decimal price = 100m)
        => Produto.Create("Test Product", price, 10, price);

    private static Pedido CreateOrder()
        => Pedido.Create(DateTime.Now, "Test Customer");

    [Fact]
    public void AddItem_ShouldCreateItemWithCorrectData()
    {
        var pedido = CreateOrder();
        var produto = CreateProduct(250m);

        pedido.AddItem(produto, 3);

        var item = pedido.Items.First();
        item.PedidoId.Should().Be(pedido.Id);
        item.ProdutoId.Should().Be(produto.Id);
        item.Quantidade.Should().Be(3);
    }

    [Fact]
    public void AddItem_ShouldCaptureUnitPriceFromProduct()
    {
        var pedido = CreateOrder();
        var produto = CreateProduct(199.99m);

        pedido.AddItem(produto, 1);

        var item = pedido.Items.First();
        item.UnitPrice.Value.Should().Be(199.99m);
    }

    [Fact]
    public void AddItem_UpdateQuantity_WithPositiveValue_ShouldUpdate()
    {
        var pedido = CreateOrder();
        var produto = CreateProduct();
        pedido.AddItem(produto, 2);
        pedido.AddItem(produto, 3);

        var item = pedido.Items.First();
        item.Quantidade.Should().Be(5);
    }

    [Fact]
    public void TotalAmount_ShouldCalculatePriceTimesQuantity()
    {
        var pedido = CreateOrder();
        var produto = CreateProduct(50m);

        pedido.AddItem(produto, 4);

        var item = pedido.Items.First();
        item.TotalAmount.Value.Should().Be(200m);
    }
}
