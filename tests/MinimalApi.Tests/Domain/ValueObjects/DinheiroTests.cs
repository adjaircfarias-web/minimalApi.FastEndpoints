using FluentAssertions;
using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Tests.Domain.ValueObjects;

public class DinheiroTests
{
    [Fact]
    public void Criar_ComValorPositivo_DeveCriarInstancia()
    {
        var dinheiro = Dinheiro.Criar(100.50m);

        dinheiro.Valor.Should().Be(100.50m);
    }

    [Fact]
    public void Criar_ComValorZero_DeveCriarInstancia()
    {
        var dinheiro = Dinheiro.Criar(0m);

        dinheiro.Valor.Should().Be(0m);
    }

    [Fact]
    public void Criar_ComValorNegativo_DeveLancarArgumentException()
    {
        var act = () => Dinheiro.Criar(-10m);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*negativo*");
    }

    [Fact]
    public void Criar_DeveArredondarPara2CasasDecimais()
    {
        var dinheiro = Dinheiro.Criar(10.999m);

        dinheiro.Valor.Should().Be(11.00m);
    }

    [Fact]
    public void OperadorSoma_DeveRetornarSomaCorreta()
    {
        var a = Dinheiro.Criar(10.50m);
        var b = Dinheiro.Criar(20.30m);

        var resultado = a + b;

        resultado.Valor.Should().Be(30.80m);
    }

    [Fact]
    public void OperadorMultiplicacao_DeveRetornarResultadoCorreto()
    {
        var dinheiro = Dinheiro.Criar(25.00m);

        var resultado = dinheiro * 3;

        resultado.Valor.Should().Be(75.00m);
    }

    [Fact]
    public void ConversaoImplicita_DeveRetornarDecimal()
    {
        var dinheiro = Dinheiro.Criar(99.99m);

        decimal valor = dinheiro;

        valor.Should().Be(99.99m);
    }
}
