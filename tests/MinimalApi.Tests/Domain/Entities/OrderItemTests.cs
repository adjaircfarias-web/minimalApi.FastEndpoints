using FluentAssertions;
using MinimalApi.Domain.Entities;

namespace MinimalApi.Tests.Domain.Entities;

public class OrderItemTests
{
    private static Product CreateProduct(decimal price = 100m)
        => Product.Create("Test Product", price, 10, price);

    private static Order CreateOrder()
        => Order.Create(DateTime.Now, "Test Customer");

    [Fact]
    public void AddItem_ShouldCreateItemWithCorrectData()
    {
        var order = CreateOrder();
        var product = CreateProduct(250m);

        order.AddItem(product, 3);

        var item = order.Items.First();
        item.OrderId.Should().Be(order.Id);
        item.ProductId.Should().Be(product.Id);
        item.Quantity.Should().Be(3);
    }

    [Fact]
    public void AddItem_ShouldCaptureUnitPriceFromProduct()
    {
        var order = CreateOrder();
        var product = CreateProduct(199.99m);

        order.AddItem(product, 1);

        var item = order.Items.First();
        item.UnitPrice.Value.Should().Be(199.99m);
    }

    [Fact]
    public void AddItem_UpdateQuantity_WithPositiveValue_ShouldUpdate()
    {
        var order = CreateOrder();
        var product = CreateProduct();
        order.AddItem(product, 2);
        order.AddItem(product, 3);

        var item = order.Items.First();
        item.Quantity.Should().Be(5);
    }

    [Fact]
    public void TotalAmount_ShouldCalculatePriceTimesQuantity()
    {
        var order = CreateOrder();
        var product = CreateProduct(50m);

        order.AddItem(product, 4);

        var item = order.Items.First();
        item.TotalAmount.Value.Should().Be(200m);
    }
}
