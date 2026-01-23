using FluentAssertions;
using Moq;
using MinimalApi.Application.DTOs.Produtos;
using MinimalApi.Application.Interfaces;
using MinimalApi.Application.Services;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Exceptions;
using MinimalApi.Domain.Interfaces.Repositories;

namespace MinimalApi.Tests.Application.Services;

public class ProdutoServiceTests
{
    private readonly Mock<IProdutoRepository> _produtoRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly ProdutoService _sut;

    public ProdutoServiceTests()
    {
        _produtoRepositoryMock = new Mock<IProdutoRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _sut = new ProdutoService(_produtoRepositoryMock.Object, _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task CriarAsync_ComDadosValidos_DeveCriarERetornarResponse()
    {
        var request = new ProdutoRequest("Notebook", 3500m, 10, 3500m, "Dell Inspiron");
        _produtoRepositoryMock
            .Setup(r => r.AdicionarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto p, CancellationToken _) => p);

        var result = await _sut.CriarAsync(request);

        result.NomeProduto.Should().Be("Notebook");
        result.Preco.Should().Be(3500m);
        result.Quantidade.Should().Be(10);
        result.Descricao.Should().Be("Dell Inspiron");
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CriarAsync_DeveAdicionarNoRepositorioECommitar()
    {
        var request = new ProdutoRequest("Mouse", 50m, 20, 50m, null);
        _produtoRepositoryMock
            .Setup(r => r.AdicionarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto p, CancellationToken _) => p);

        await _sut.CriarAsync(request);

        _produtoRepositoryMock.Verify(
            r => r.AdicionarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(
            u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ObterPorIdAsync_ComIdExistente_DeveRetornarResponse()
    {
        var produto = Produto.Criar("Teclado", 200m, 5, 200m, "Mecanico");
        _produtoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        var result = await _sut.ObterPorIdAsync(produto.Id);

        result.Should().NotBeNull();
        result!.NomeProduto.Should().Be("Teclado");
        result.Id.Should().Be(produto.Id);
    }

    [Fact]
    public async Task ObterPorIdAsync_ComIdInexistente_DeveRetornarNull()
    {
        _produtoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        var result = await _sut.ObterPorIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task ObterTodosAsync_DeveRetornarListaDeProdutos()
    {
        var produtos = new List<Produto>
        {
            Produto.Criar("Produto A", 100m, 5, 100m),
            Produto.Criar("Produto B", 200m, 10, 200m)
        };
        _produtoRepositoryMock
            .Setup(r => r.ObterTodosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(produtos);

        var result = await _sut.ObterTodosAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task AtualizarAsync_ComIdExistente_DeveAtualizarERetornar()
    {
        var produto = Produto.Criar("Original", 100m, 5, 100m);
        _produtoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);
        var request = new AtualizarProdutoRequest("Atualizado", 150m, 8, 150m, "Nova descricao");

        var result = await _sut.AtualizarAsync(produto.Id, request);

        result.NomeProduto.Should().Be("Atualizado");
        result.Preco.Should().Be(150m);
        result.Quantidade.Should().Be(8);
        _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AtualizarAsync_ComIdInexistente_DeveLancarEntidadeNaoEncontradaException()
    {
        _produtoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);
        var request = new AtualizarProdutoRequest("Novo", 100m, 5, 100m, null);

        var act = () => _sut.AtualizarAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<EntidadeNaoEncontradaException>();
    }

    [Fact]
    public async Task DeletarAsync_ComIdExistente_DeveRemoverERetornarTrue()
    {
        var produto = Produto.Criar("Para Deletar", 50m, 3, 50m);
        _produtoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        var result = await _sut.DeletarAsync(produto.Id);

        result.Should().BeTrue();
        _produtoRepositoryMock.Verify(r => r.Remover(produto), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
