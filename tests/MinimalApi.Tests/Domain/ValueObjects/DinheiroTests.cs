using FluentAssertions;
using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Tests.Domain.ValueObjects;

public class DinheiroTests
{
    [Fact]
    public void Create_WithPositiveValue_ShouldCreateInstance()
    {
        var dinheiro = Money.Create(100.50m);

        dinheiro.Value.Should().Be(100.50m);
    }

    [Fact]
    public void Create_WithZeroValue_ShouldCreateInstance()
    {
        var dinheiro = Money.Create(0m);

        dinheiro.Value.Should().Be(0m);
    }

    [Fact]
    public void Create_WithNegativeValue_ShouldThrowArgumentException()
    {
        var act = () => Money.Create(-10m);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*negative*");
    }

    [Fact]
    public void Create_ShouldRoundTo2DecimalPlaces()
    {
        var dinheiro = Money.Create(10.999m);

        dinheiro.Value.Should().Be(11.00m);
    }

    [Fact]
    public void AdditionOperator_ShouldReturnCorrectSum()
    {
        var a = Money.Create(10.50m);
        var b = Money.Create(20.30m);

        var resultado = a + b;

        resultado.Value.Should().Be(30.80m);
    }

    [Fact]
    public void MultiplicationOperator_ShouldReturnCorrectResult()
    {
        var dinheiro = Money.Create(25.00m);

        var resultado = dinheiro * 3;

        resultado.Value.Should().Be(75.00m);
    }

    [Fact]
    public void ImplicitConversion_ShouldReturnDecimal()
    {
        var dinheiro = Money.Create(99.99m);

        decimal valor = dinheiro;

        valor.Should().Be(99.99m);
    }
}
