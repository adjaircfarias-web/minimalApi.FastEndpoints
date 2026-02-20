using FluentAssertions;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Exceptions;

namespace MinimalApi.Tests.Domain.Entities;

public class ProdutoTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateProduct()
    {
        var produto = Produto.Create("Notebook", 3500m, 10, 3500m, "Notebook Dell");

        produto.ProductName.Should().Be("Notebook");
        produto.Price.Value.Should().Be(3500m);
        produto.Stock.Value.Should().Be(10);
        produto.Amount.Value.Should().Be(3500m);
        produto.Description.Should().Be("Notebook Dell");
        produto.Id.Should().NotBeEmpty();
        produto.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
    }

    [Fact]
    public void Create_WithNullName_ShouldThrowArgumentNullException()
    {
        var act = () => Produto.Create(null!, 100m, 10, 100m);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Create_WithOptionalDescription_ShouldAllowNull()
    {
        var produto = Produto.Create("Mouse", 50m, 20, 50m);

        produto.Description.Should().BeNull();
    }

    [Fact]
    public void Update_WithValidData_ShouldUpdateProduct()
    {
        var produto = Produto.Create("Notebook", 3500m, 10, 3500m);

        produto.Update("Notebook Pro", 4500m, 15, 4500m, "Pro Version");

        produto.ProductName.Should().Be("Notebook Pro");
        produto.Price.Value.Should().Be(4500m);
        produto.Stock.Value.Should().Be(15);
        produto.Amount.Value.Should().Be(4500m);
        produto.Description.Should().Be("Pro Version");
    }

    [Fact]
    public void Update_ShouldSetUpdatedAt()
    {
        var produto = Produto.Create("Notebook", 3500m, 10, 3500m);

        produto.Update("Notebook Pro", 4500m, 15, 4500m, null);

        produto.UpdatedAt.Should().NotBeNull();
        produto.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
    }

    [Fact]
    public void ReduceStock_WithEnoughStock_ShouldReduce()
    {
        var produto = Produto.Create("Notebook", 3500m, 10, 3500m);

        produto.ReduceStock(3);

        produto.Stock.Value.Should().Be(7);
    }

    [Fact]
    public void ReduceStock_WithInsufficientStock_ShouldThrowInsufficientStockException()
    {
        var produto = Produto.Create("Notebook", 3500m, 5, 3500m);

        var act = () => produto.ReduceStock(10);

        act.Should().Throw<InsufficientStockException>()
            .Which.ProductName.Should().Be("Notebook");
    }

    [Fact]
    public void IncreaseStock_ShouldIncreaseQuantity()
    {
        var produto = Produto.Create("Notebook", 3500m, 10, 3500m);

        produto.IncreaseStock(5);

        produto.Stock.Value.Should().Be(15);
    }

    [Fact]
    public void IncreaseStock_ShouldSetUpdatedAt()
    {
        var produto = Produto.Create("Notebook", 3500m, 10, 3500m);

        produto.IncreaseStock(5);

        produto.UpdatedAt.Should().NotBeNull();
    }
}
