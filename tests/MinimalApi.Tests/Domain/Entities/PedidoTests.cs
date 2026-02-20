using FluentAssertions;
using MinimalApi.Domain.Entities;

namespace MinimalApi.Tests.Domain.Entities;

public class PedidoTests
{
    private static Produto CreateProduct(string name = "Notebook", decimal price = 3500m, int qtd = 10)
        => Produto.Create(name, price, qtd, price);

    [Fact]
    public void Create_WithValidData_ShouldCreateOrder()
    {
        var data = new DateTime(2026, 1, 23);

        var pedido = Pedido.Create(data, "Joao Silva");

        pedido.OrderDate.Should().Be(data);
        pedido.CustomerName.Should().Be("Joao Silva");
        pedido.Items.Should().BeEmpty();
        pedido.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_WithNullCustomer_ShouldThrowArgumentNullException()
    {
        var act = () => Pedido.Create(DateTime.Now, null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AddItem_WithValidProduct_ShouldAddItem()
    {
        var pedido = Pedido.Create(DateTime.Now, "Customer");
        var produto = CreateProduct();

        pedido.AddItem(produto, 2);

        pedido.Items.Should().HaveCount(1);
        pedido.Items.First().Quantidade.Should().Be(2);
        pedido.Items.First().ProdutoId.Should().Be(produto.Id);
    }

    [Fact]
    public void AddItem_WithExistingProduct_ShouldUpdateQuantity()
    {
        var pedido = Pedido.Create(DateTime.Now, "Customer");
        var produto = CreateProduct();

        pedido.AddItem(produto, 2);
        pedido.AddItem(produto, 3);

        pedido.Items.Should().HaveCount(1);
        pedido.Items.First().Quantidade.Should().Be(5);
    }

    [Fact]
    public void AddItem_WithNullProduct_ShouldThrowArgumentNullException()
    {
        var pedido = Pedido.Create(DateTime.Now, "Customer");

        var act = () => pedido.AddItem(null!, 2);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AddItem_WithZeroQuantity_ShouldThrowArgumentException()
    {
        var pedido = Pedido.Create(DateTime.Now, "Customer");
        var produto = CreateProduct();

        var act = () => pedido.AddItem(produto, 0);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*greater than zero*");
    }

    [Fact]
    public void RemoveItem_WithExistingProduct_ShouldRemoveItem()
    {
        var pedido = Pedido.Create(DateTime.Now, "Customer");
        var produto = CreateProduct();
        pedido.AddItem(produto, 2);

        pedido.RemoveItem(produto.Id);

        pedido.Items.Should().BeEmpty();
    }

    [Fact]
    public void RemoveItem_WithNonExistentProduct_ShouldNotThrowException()
    {
        var pedido = Pedido.Create(DateTime.Now, "Customer");

        var act = () => pedido.RemoveItem(Guid.NewGuid());

        act.Should().NotThrow();
    }

    [Fact]
    public void Update_ShouldUpdateDataAndTimestamp()
    {
        var pedido = Pedido.Create(DateTime.Now, "Original Customer");
        var novaData = new DateTime(2026, 6, 15);

        pedido.Update(novaData, "New Customer");

        pedido.OrderDate.Should().Be(novaData);
        pedido.CustomerName.Should().Be("New Customer");
        pedido.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void TotalAmount_ShouldCalculateSumOfItems()
    {
        var pedido = Pedido.Create(DateTime.Now, "Customer");
        var produto1 = Produto.Create("Product A", 100m, 10, 100m);
        var produto2 = Produto.Create("Product B", 50m, 10, 50m);

        pedido.AddItem(produto1, 2); // 200
        pedido.AddItem(produto2, 3); // 150

        pedido.TotalAmount.Value.Should().Be(350m);
    }
}
