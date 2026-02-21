using FluentAssertions;
using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Tests.Domain.ValueObjects;

public class QuantidadeTests
{
    [Fact]
    public void Create_WithPositiveValue_ShouldCreateInstance()
    {
        var quantidade = Quantity.Create(10);

        quantidade.Value.Should().Be(10);
    }

    [Fact]
    public void Create_WithZeroValue_ShouldCreateInstance()
    {
        var quantidade = Quantity.Create(0);

        quantidade.Value.Should().Be(0);
    }

    [Fact]
    public void Create_WithNegativeValue_ShouldThrowArgumentException()
    {
        var act = () => Quantity.Create(-1);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*negative*");
    }

    [Fact]
    public void HasEnoughStock_WhenSufficient_ShouldReturnTrue()
    {
        var quantidade = Quantity.Create(10);

        quantidade.HasEnoughStock(5).Should().BeTrue();
    }

    [Fact]
    public void HasEnoughStock_WhenInsufficient_ShouldReturnFalse()
    {
        var quantidade = Quantity.Create(3);

        quantidade.HasEnoughStock(5).Should().BeFalse();
    }

    [Fact]
    public void Subtract_WithValidQuantity_ShouldReturnNewQuantity()
    {
        var quantidade = Quantity.Create(10);

        var resultado = quantidade.Subtract(3);

        resultado.Value.Should().Be(7);
    }

    [Fact]
    public void Subtract_WithQuantityGreaterThanStock_ShouldThrowException()
    {
        var quantidade = Quantity.Create(5);

        var act = () => quantidade.Subtract(10);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*insufficient*");
    }

    [Fact]
    public void Add_ShouldReturnSummedQuantity()
    {
        var quantidade = Quantity.Create(10);

        var resultado = quantidade.Add(5);

        resultado.Value.Should().Be(15);
    }
}
