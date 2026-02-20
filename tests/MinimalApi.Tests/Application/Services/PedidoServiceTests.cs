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

    private static Produto CreateProduct(string name = "Notebook", decimal price = 3500m, int qtd = 10)
        => Produto.Create(name, price, qtd, price);

    [Fact]
    public async Task CreateAsync_WithEnoughStock_ShouldCreateOrder()
    {
        var produto = CreateProduct();
        var request = new PedidoRequest(DateTime.Now, "Joao", produto.Id, 3);
        _produtoRepositoryMock
            .Setup(r => r.GetByIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);
        _pedidoRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Pedido>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido p, CancellationToken _) => p);

        var result = await _sut.CreateAsync(request);

        result.CustomerName.Should().Be("Joao");
        result.Items.Should().HaveCount(1);
        result.Items.First().Quantity.Should().Be(3);
        result.TotalAmount.Should().Be(10500m);
    }

    [Fact]
    public async Task CreateAsync_WithEnoughStock_ShouldReduceProductStock()
    {
        var produto = CreateProduct(qtd: 10);
        var request = new PedidoRequest(DateTime.Now, "Maria", produto.Id, 4);
        _produtoRepositoryMock
            .Setup(r => r.GetByIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);
        _pedidoRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Pedido>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido p, CancellationToken _) => p);

        await _sut.CreateAsync(request);

        produto.Stock.Value.Should().Be(6);
        _produtoRepositoryMock.Verify(r => r.Update(produto), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithNonExistingProduct_ShouldThrowEntityNotFoundException()
    {
        var produtoId = Guid.NewGuid();
        var request = new PedidoRequest(DateTime.Now, "Carlos", produtoId, 1);
        _produtoRepositoryMock
            .Setup(r => r.GetByIdAsync(produtoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        var act = () => _sut.CreateAsync(request);

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_WithInsufficientStock_ShouldThrowInsufficientStockException()
    {
        var produto = CreateProduct(qtd: 3);
        var request = new PedidoRequest(DateTime.Now, "Ana", produto.Id, 10);
        _produtoRepositoryMock
            .Setup(r => r.GetByIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        var act = () => _sut.CreateAsync(request);

        var ex = await act.Should().ThrowAsync<InsufficientStockException>();
        ex.Which.AvailableQuantity.Should().Be(3);
        ex.Which.RequestedQuantity.Should().Be(10);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnOrderWithItems()
    {
        var produto = CreateProduct();
        var pedido = Pedido.Create(DateTime.Now, "Customer");
        pedido.AddItem(produto, 2);
        _pedidoRepositoryMock
            .Setup(r => r.GetWithItemsAsync(pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        var result = await _sut.GetByIdAsync(pedido.Id);

        result.Should().NotBeNull();
        result!.CustomerName.Should().Be("Customer");
        result.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        _pedidoRepositoryMock
            .Setup(r => r.GetWithItemsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetPaginatedAsync_ShouldReturnPaginatedData()
    {
        var produto = CreateProduct();
        var pedido1 = Pedido.Create(DateTime.Now, "Customer 1");
        pedido1.AddItem(produto, 1);
        var pedido2 = Pedido.Create(DateTime.Now, "Customer 2");
        pedido2.AddItem(produto, 2);
        var pedidos = new List<Pedido> { pedido1, pedido2 };
        _pedidoRepositoryMock
            .Setup(r => r.GetPaginatedAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((pedidos.AsEnumerable(), 2));
        var request = new PaginationRequest(1, 10);

        var result = await _sut.GetPaginatedAsync(request);

        result.Data.Should().HaveCount(2);
        result.TotalRecords.Should().Be(2);
        result.CurrentPage.Should().Be(1);
    }

    [Fact]
    public async Task GetPaginatedAsync_ShouldCalculateTotalPagesCorrectly()
    {
        var produto = CreateProduct();
        var pedido = Pedido.Create(DateTime.Now, "Customer");
        pedido.AddItem(produto, 1);
        _pedidoRepositoryMock
            .Setup(r => r.GetPaginatedAsync(1, 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Pedido> { pedido }.AsEnumerable(), 12));
        var request = new PaginationRequest(1, 5);

        var result = await _sut.GetPaginatedAsync(request);

        result.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task UpdateAsync_WithExistingId_ShouldUpdateData()
    {
        var produto = CreateProduct();
        var pedido = Pedido.Create(DateTime.Now, "Original");
        pedido.AddItem(produto, 1);
        _pedidoRepositoryMock
            .Setup(r => r.GetWithItemsAsync(pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);
        var novaData = new DateTime(2026, 6, 15);
        var request = new AtualizarPedidoRequest(novaData, "Updated");

        var result = await _sut.UpdateAsync(pedido.Id, request);

        result.CustomerName.Should().Be("Updated");
        result.OrderDate.Should().Be(novaData);
        _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithNonExistingId_ShouldThrowEntityNotFoundException()
    {
        _pedidoRepositoryMock
            .Setup(r => r.GetWithItemsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido?)null);
        var request = new AtualizarPedidoRequest(DateTime.Now, "New");

        var act = () => _sut.UpdateAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_WithExistingId_ShouldRestoreStockAndRemove()
    {
        var produto = CreateProduct(qtd: 7);
        var pedido = Pedido.Create(DateTime.Now, "Customer");
        pedido.AddItem(produto, 3);
        _pedidoRepositoryMock
            .Setup(r => r.GetWithItemsAsync(pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);
        _produtoRepositoryMock
            .Setup(r => r.GetByIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        var result = await _sut.DeleteAsync(pedido.Id);

        result.Should().BeTrue();
        produto.Stock.Value.Should().Be(10);
        _pedidoRepositoryMock.Verify(r => r.Remove(pedido), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistingId_ShouldReturnFalse()
    {
        _pedidoRepositoryMock
            .Setup(r => r.GetWithItemsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido?)null);

        var result = await _sut.DeleteAsync(Guid.NewGuid());

        result.Should().BeFalse();
    }
}
