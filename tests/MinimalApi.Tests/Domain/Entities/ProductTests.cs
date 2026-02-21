using FluentAssertions;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Exceptions;

namespace MinimalApi.Tests.Domain.Entities;

public class ProductTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateProduct()
    {
        var product = Product.Create("Notebook", 3500m, 10, 3500m, "Notebook Dell");

        product.ProductName.Should().Be("Notebook");
        product.Price.Value.Should().Be(3500m);
        product.Stock.Value.Should().Be(10);
        product.Amount.Value.Should().Be(3500m);
        product.Description.Should().Be("Notebook Dell");
    }

    [Fact]
    public void Create_WithNullName_ShouldThrowArgumentNullException()
    {
        var act = () => Product.Create(null!, 100m, 10, 100m);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Update_ShouldUpdateProductData()
    {
        var product = Product.Create("Mouse", 50m, 20, 50m);

        product.Update("Mouse Gamer", 80m, 15, 80m, "Wireless");

        product.ProductName.Should().Be("Mouse Gamer");
        product.Price.Value.Should().Be(80m);
        product.Stock.Value.Should().Be(15);
    }

    [Fact]
    public void ReduceStock_WithEnoughStock_ShouldReduceStock()
    {
        var product = Product.Create("Notebook", 3500m, 10, 3500m);

        product.ReduceStock(3);

        product.Stock.Value.Should().Be(7);
    }

    [Fact]
    public void ReduceStock_WithInsufficientStock_ShouldThrowInsufficientStockException()
    {
        var product = Product.Create("Notebook", 3500m, 5, 3500m);

        var act = () => product.ReduceStock(10);

        act.Should().Throw<InsufficientStockException>()
            .Which.AvailableQuantity.Should().Be(5);
    }

    [Fact]
    public void IncreaseStock_ShouldIncreaseStock()
    {
        var product = Product.Create("Notebook", 3500m, 10, 3500m);

        product.IncreaseStock(5);

        product.Stock.Value.Should().Be(15);
    }
}
