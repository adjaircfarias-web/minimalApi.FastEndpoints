using FluentAssertions;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Exceptions;

namespace MinimalApi.Tests.Domain.Entities;

public class ProdutoTests
{
    [Fact]
    public void Criar_ComDadosValidos_DeveCriarProduto()
    {
        var produto = Produto.Criar("Notebook", 3500m, 10, 3500m, "Notebook Dell");

        produto.NomeProduto.Should().Be("Notebook");
        produto.Preco.Valor.Should().Be(3500m);
        produto.Quantidade.Valor.Should().Be(10);
        produto.Valor.Valor.Should().Be(3500m);
        produto.Descricao.Should().Be("Notebook Dell");
        produto.Id.Should().NotBeEmpty();
        produto.CriadoEm.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
    }

    [Fact]
    public void Criar_ComNomeNulo_DeveLancarArgumentNullException()
    {
        var act = () => Produto.Criar(null!, 100m, 10, 100m);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Criar_ComDescricaoOpcional_DevePermitirNulo()
    {
        var produto = Produto.Criar("Mouse", 50m, 20, 50m);

        produto.Descricao.Should().BeNull();
    }

    [Fact]
    public void Atualizar_ComDadosValidos_DeveAtualizarProduto()
    {
        var produto = Produto.Criar("Notebook", 3500m, 10, 3500m);

        produto.Atualizar("Notebook Pro", 4500m, 15, 4500m, "Versao Pro");

        produto.NomeProduto.Should().Be("Notebook Pro");
        produto.Preco.Valor.Should().Be(4500m);
        produto.Quantidade.Valor.Should().Be(15);
        produto.Valor.Valor.Should().Be(4500m);
        produto.Descricao.Should().Be("Versao Pro");
    }

    [Fact]
    public void Atualizar_DeveDefinirAtualizadoEm()
    {
        var produto = Produto.Criar("Notebook", 3500m, 10, 3500m);

        produto.Atualizar("Notebook Pro", 4500m, 15, 4500m, null);

        produto.AtualizadoEm.Should().NotBeNull();
        produto.AtualizadoEm.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
    }

    [Fact]
    public void ReduzirEstoque_ComEstoqueSuficiente_DeveReduzir()
    {
        var produto = Produto.Criar("Notebook", 3500m, 10, 3500m);

        produto.ReduzirEstoque(3);

        produto.Quantidade.Valor.Should().Be(7);
    }

    [Fact]
    public void ReduzirEstoque_ComEstoqueInsuficiente_DeveLancarEstoqueInsuficienteException()
    {
        var produto = Produto.Criar("Notebook", 3500m, 5, 3500m);

        var act = () => produto.ReduzirEstoque(10);

        act.Should().Throw<EstoqueInsuficienteException>()
            .Which.NomeProduto.Should().Be("Notebook");
    }

    [Fact]
    public void AumentarEstoque_DeveAumentarQuantidade()
    {
        var produto = Produto.Criar("Notebook", 3500m, 10, 3500m);

        produto.AumentarEstoque(5);

        produto.Quantidade.Valor.Should().Be(15);
    }

    [Fact]
    public void AumentarEstoque_DeveDefinirAtualizadoEm()
    {
        var produto = Produto.Criar("Notebook", 3500m, 10, 3500m);

        produto.AumentarEstoque(5);

        produto.AtualizadoEm.Should().NotBeNull();
    }
}
