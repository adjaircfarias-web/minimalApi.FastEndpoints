using FluentAssertions;
using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Tests.Domain.ValueObjects;

public class QuantidadeTests
{
    [Fact]
    public void Criar_ComValorPositivo_DeveCriarInstancia()
    {
        var quantidade = Quantidade.Criar(10);

        quantidade.Valor.Should().Be(10);
    }

    [Fact]
    public void Criar_ComValorZero_DeveCriarInstancia()
    {
        var quantidade = Quantidade.Criar(0);

        quantidade.Valor.Should().Be(0);
    }

    [Fact]
    public void Criar_ComValorNegativo_DeveLancarArgumentException()
    {
        var act = () => Quantidade.Criar(-1);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*negativa*");
    }

    [Fact]
    public void TemEstoqueSuficiente_QuandoSuficiente_DeveRetornarTrue()
    {
        var quantidade = Quantidade.Criar(10);

        quantidade.TemEstoqueSuficiente(5).Should().BeTrue();
    }

    [Fact]
    public void TemEstoqueSuficiente_QuandoInsuficiente_DeveRetornarFalse()
    {
        var quantidade = Quantidade.Criar(3);

        quantidade.TemEstoqueSuficiente(5).Should().BeFalse();
    }

    [Fact]
    public void Subtrair_ComQuantidadeValida_DeveRetornarNovaQuantidade()
    {
        var quantidade = Quantidade.Criar(10);

        var resultado = quantidade.Subtrair(3);

        resultado.Valor.Should().Be(7);
    }

    [Fact]
    public void Subtrair_ComQuantidadeMaiorQueEstoque_DeveLancarException()
    {
        var quantidade = Quantidade.Criar(5);

        var act = () => quantidade.Subtrair(10);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*insuficiente*");
    }

    [Fact]
    public void Adicionar_DeveRetornarQuantidadeSomada()
    {
        var quantidade = Quantidade.Criar(10);

        var resultado = quantidade.Adicionar(5);

        resultado.Valor.Should().Be(15);
    }
}
