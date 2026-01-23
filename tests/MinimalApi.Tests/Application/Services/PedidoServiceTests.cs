using FluentAssertions;
using Moq;
using MinimalApi.Application.DTOs.Common;
using MinimalApi.Application.DTOs.Pedidos;
using MinimalApi.Application.Interfaces;
using MinimalApi.Application.Services;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Exceptions;
using MinimalApi.Domain.Interfaces.Repositories;

namespace MinimalApi.Tests.Application.Services;

public class PedidoServiceTests
{
    private readonly Mock<IPedidoRepository> _pedidoRepositoryMock;
    private readonly Mock<IProdutoRepository> _produtoRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly PedidoService _sut;

    public PedidoServiceTests()
    {
        _pedidoRepositoryMock = new Mock<IPedidoRepository>();
        _produtoRepositoryMock = new Mock<IProdutoRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _sut = new PedidoService(
            _pedidoRepositoryMock.Object,
            _produtoRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    private static Produto CriarProduto(string nome = "Notebook", decimal preco = 3500m, int qtd = 10)
        => Produto.Criar(nome, preco, qtd, preco);

    [Fact]
    public async Task CriarAsync_ComEstoqueSuficiente_DeveCriarPedido()
    {
        var produto = CriarProduto();
        var request = new PedidoRequest(DateTime.Now, "Joao", produto.Id, 3);
        _produtoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);
        _pedidoRepositoryMock
            .Setup(r => r.AdicionarAsync(It.IsAny<Pedido>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido p, CancellationToken _) => p);

        var result = await _sut.CriarAsync(request);

        result.NomeCliente.Should().Be("Joao");
        result.Itens.Should().HaveCount(1);
        result.Itens.First().Quantidade.Should().Be(3);
        result.ValorTotal.Should().Be(10500m); // 3500 * 3
    }

    [Fact]
    public async Task CriarAsync_ComEstoqueSuficiente_DeveReduzirEstoqueDoProduto()
    {
        var produto = CriarProduto(qtd: 10);
        var request = new PedidoRequest(DateTime.Now, "Maria", produto.Id, 4);
        _produtoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);
        _pedidoRepositoryMock
            .Setup(r => r.AdicionarAsync(It.IsAny<Pedido>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido p, CancellationToken _) => p);

        await _sut.CriarAsync(request);

        produto.Quantidade.Valor.Should().Be(6); // 10 - 4
        _produtoRepositoryMock.Verify(r => r.Atualizar(produto), Times.Once);
    }

    [Fact]
    public async Task CriarAsync_ComProdutoInexistente_DeveLancarEntidadeNaoEncontradaException()
    {
        var produtoId = Guid.NewGuid();
        var request = new PedidoRequest(DateTime.Now, "Carlos", produtoId, 1);
        _produtoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(produtoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        var act = () => _sut.CriarAsync(request);

        await act.Should().ThrowAsync<EntidadeNaoEncontradaException>();
    }

    [Fact]
    public async Task CriarAsync_ComEstoqueInsuficiente_DeveLancarEstoqueInsuficienteException()
    {
        var produto = CriarProduto(qtd: 3);
        var request = new PedidoRequest(DateTime.Now, "Ana", produto.Id, 10);
        _produtoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        var act = () => _sut.CriarAsync(request);

        var ex = await act.Should().ThrowAsync<EstoqueInsuficienteException>();
        ex.Which.QuantidadeDisponivel.Should().Be(3);
        ex.Which.QuantidadeSolicitada.Should().Be(10);
    }

    [Fact]
    public async Task ObterPorIdAsync_ComIdExistente_DeveRetornarPedidoComItens()
    {
        var produto = CriarProduto();
        var pedido = Pedido.Criar(DateTime.Now, "Cliente");
        pedido.AdicionarItem(produto, 2);
        _pedidoRepositoryMock
            .Setup(r => r.ObterComItensAsync(pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        var result = await _sut.ObterPorIdAsync(pedido.Id);

        result.Should().NotBeNull();
        result!.NomeCliente.Should().Be("Cliente");
        result.Itens.Should().HaveCount(1);
    }

    [Fact]
    public async Task ObterPorIdAsync_ComIdInexistente_DeveRetornarNull()
    {
        _pedidoRepositoryMock
            .Setup(r => r.ObterComItensAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido?)null);

        var result = await _sut.ObterPorIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task ListarPaginadoAsync_DeveRetornarDadosPaginados()
    {
        var produto = CriarProduto();
        var pedido1 = Pedido.Criar(DateTime.Now, "Cliente 1");
        pedido1.AdicionarItem(produto, 1);
        var pedido2 = Pedido.Criar(DateTime.Now, "Cliente 2");
        pedido2.AdicionarItem(produto, 2);
        var pedidos = new List<Pedido> { pedido1, pedido2 };
        _pedidoRepositoryMock
            .Setup(r => r.ObterPaginadoAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((pedidos.AsEnumerable(), 2));
        var request = new PaginacaoRequest(1, 10);

        var result = await _sut.ListarPaginadoAsync(request);

        result.Dados.Should().HaveCount(2);
        result.TotalRegistros.Should().Be(2);
        result.PaginaAtual.Should().Be(1);
    }

    [Fact]
    public async Task ListarPaginadoAsync_DeveCalcularTotalPaginasCorretamente()
    {
        var produto = CriarProduto();
        var pedido = Pedido.Criar(DateTime.Now, "Cliente");
        pedido.AdicionarItem(produto, 1);
        _pedidoRepositoryMock
            .Setup(r => r.ObterPaginadoAsync(1, 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Pedido> { pedido }.AsEnumerable(), 12));
        var request = new PaginacaoRequest(1, 5);

        var result = await _sut.ListarPaginadoAsync(request);

        result.TotalPaginas.Should().Be(3); // ceil(12/5) = 3
    }

    [Fact]
    public async Task AtualizarAsync_ComIdExistente_DeveAtualizarDados()
    {
        var produto = CriarProduto();
        var pedido = Pedido.Criar(DateTime.Now, "Original");
        pedido.AdicionarItem(produto, 1);
        _pedidoRepositoryMock
            .Setup(r => r.ObterComItensAsync(pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);
        var novaData = new DateTime(2026, 6, 15);
        var request = new AtualizarPedidoRequest(novaData, "Atualizado");

        var result = await _sut.AtualizarAsync(pedido.Id, request);

        result.NomeCliente.Should().Be("Atualizado");
        result.DataPedido.Should().Be(novaData);
        _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AtualizarAsync_ComIdInexistente_DeveLancarEntidadeNaoEncontradaException()
    {
        _pedidoRepositoryMock
            .Setup(r => r.ObterComItensAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido?)null);
        var request = new AtualizarPedidoRequest(DateTime.Now, "Novo");

        var act = () => _sut.AtualizarAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<EntidadeNaoEncontradaException>();
    }

    [Fact]
    public async Task DeletarAsync_ComIdExistente_DeveRestaurarEstoqueERemover()
    {
        var produto = CriarProduto(qtd: 7);
        var pedido = Pedido.Criar(DateTime.Now, "Cliente");
        pedido.AdicionarItem(produto, 3);
        _pedidoRepositoryMock
            .Setup(r => r.ObterComItensAsync(pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);
        _produtoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        var result = await _sut.DeletarAsync(pedido.Id);

        result.Should().BeTrue();
        produto.Quantidade.Valor.Should().Be(10); // 7 + 3 restaurado
        _pedidoRepositoryMock.Verify(r => r.Remover(pedido), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeletarAsync_ComIdInexistente_DeveRetornarFalse()
    {
        _pedidoRepositoryMock
            .Setup(r => r.ObterComItensAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido?)null);

        var result = await _sut.DeletarAsync(Guid.NewGuid());

        result.Should().BeFalse();
    }
}
