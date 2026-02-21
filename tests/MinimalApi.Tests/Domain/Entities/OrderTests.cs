using FluentAssertions;
using MinimalApi.Domain.Entities;

namespace MinimalApi.Tests.Domain.Entities;

public class OrderTests
{
    private static Product CreateProduct(string name = "Notebook", decimal price = 3500m, int qtd = 10)
        => Product.Create(name, price, qtd, price);

    [Fact]
    public void Create_WithValidData_ShouldCreateOrder()
    {
        var data = new DateTime(2026, 1, 23);

        var order = Order.Create(data, "Joao Silva");

        order.OrderDate.Should().Be(data);
        order.CustomerName.Should().Be("Joao Silva");
        order.Items.Should().BeEmpty();
        order.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_WithNullCustomer_ShouldThrowArgumentNullException()
    {
        var act = () => Order.Create(DateTime.Now, null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AddItem_WithValidProduct_ShouldAddItem()
    {
        var order = Order.Create(DateTime.Now, "Customer");
        var product = CreateProduct();

        order.AddItem(product, 2);

        order.Items.Should().HaveCount(1);
        order.Items.First().Quantity.Should().Be(2);
        order.Items.First().ProductId.Should().Be(product.Id);
    }

    [Fact]
    public void AddItem_WithExistingProduct_ShouldUpdateQuantity()
    {
        var order = Order.Create(DateTime.Now, "Customer");
        var product = CreateProduct();

        order.AddItem(product, 2);
        order.AddItem(product, 3);

        order.Items.Should().HaveCount(1);
        order.Items.First().Quantity.Should().Be(5);
    }

    [Fact]
    public void AddItem_WithNullProduct_ShouldThrowArgumentNullException()
    {
        var order = Order.Create(DateTime.Now, "Customer");

        var act = () => order.AddItem(null!, 2);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AddItem_WithZeroQuantity_ShouldThrowArgumentException()
    {
        var order = Order.Create(DateTime.Now, "Customer");
        var product = CreateProduct();

        var act = () => order.AddItem(product, 0);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*greater than zero*");
    }

    [Fact]
    public void RemoveItem_WithExistingProduct_ShouldRemoveItem()
    {
        var order = Order.Create(DateTime.Now, "Customer");
        var product = CreateProduct();
        order.AddItem(product, 2);

        order.RemoveItem(product.Id);

        order.Items.Should().BeEmpty();
    }

    [Fact]
    public void RemoveItem_WithNonExistentProduct_ShouldNotThrowException()
    {
        var order = Order.Create(DateTime.Now, "Customer");

        var act = () => order.RemoveItem(Guid.NewGuid());

        act.Should().NotThrow();
    }

    [Fact]
    public void Update_ShouldUpdateDataAndTimestamp()
    {
        var order = Order.Create(DateTime.Now, "Original Customer");
        var newDate = new DateTime(2026, 6, 15);

        order.Update(newDate, "New Customer");

        order.OrderDate.Should().Be(newDate);
        order.CustomerName.Should().Be("New Customer");
        order.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void TotalAmount_ShouldCalculateSumOfItems()
    {
        var order = Order.Create(DateTime.Now, "Customer");
        var product1 = Product.Create("Product A", 100m, 10, 100m);
        var product2 = Product.Create("Product B", 50m, 10, 50m);

        order.AddItem(product1, 2); // 200
        order.AddItem(product2, 3); // 150

        order.TotalAmount.Value.Should().Be(350m);
    }
}
