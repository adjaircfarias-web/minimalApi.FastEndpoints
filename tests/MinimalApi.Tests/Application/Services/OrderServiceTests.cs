using FluentAssertions;
using Moq;
using MinimalApi.Application.DTOs.Common;
using MinimalApi.Application.DTOs.Orders;
using MinimalApi.Application.Interfaces;
using MinimalApi.Application.Services;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Exceptions;
using MinimalApi.Domain.Interfaces.Repositories;

namespace MinimalApi.Tests.Application.Services;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _productRepositoryMock = new Mock<IProductRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _sut = new OrderService(
            _orderRepositoryMock.Object,
            _productRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    private static Product CreateProduct(string name = "Notebook", decimal price = 3500m, int qtd = 10)
        => Product.Create(name, price, qtd, price);

    [Fact]
    public async Task CreateAsync_WithEnoughStock_ShouldCreateOrder()
    {
        var product = CreateProduct();
        var request = new OrderRequest(DateTime.Now, "Joao", product.Id, 3);
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        _orderRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order p, CancellationToken _) => p);

        var result = await _sut.CreateAsync(request);

        result.CustomerName.Should().Be("Joao");
        result.Items.Should().HaveCount(1);
        result.Items.First().Quantity.Should().Be(3);
        result.TotalAmount.Should().Be(10500m);
    }

    [Fact]
    public async Task CreateAsync_WithEnoughStock_ShouldReduceProductStock()
    {
        var product = CreateProduct(qtd: 10);
        var request = new OrderRequest(DateTime.Now, "Maria", product.Id, 4);
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        _orderRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order p, CancellationToken _) => p);

        await _sut.CreateAsync(request);

        product.Stock.Value.Should().Be(6);
        _productRepositoryMock.Verify(r => r.Update(product), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithNonExistingProduct_ShouldThrowEntityNotFoundException()
    {
        var productId = Guid.NewGuid();
        var request = new OrderRequest(DateTime.Now, "Carlos", productId, 1);
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var act = () => _sut.CreateAsync(request);

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_WithInsufficientStock_ShouldThrowInsufficientStockException()
    {
        var product = CreateProduct(qtd: 3);
        var request = new OrderRequest(DateTime.Now, "Ana", product.Id, 10);
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var act = () => _sut.CreateAsync(request);

        var ex = await act.Should().ThrowAsync<InsufficientStockException>();
        ex.Which.AvailableQuantity.Should().Be(3);
        ex.Which.RequestedQuantity.Should().Be(10);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnOrderWithItems()
    {
        var product = CreateProduct();
        var order = Order.Create(DateTime.Now, "Customer");
        order.AddItem(product, 2);
        _orderRepositoryMock
            .Setup(r => r.GetWithItemsAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var result = await _sut.GetByIdAsync(order.Id);

        result.Should().NotBeNull();
        result!.CustomerName.Should().Be("Customer");
        result.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        _orderRepositoryMock
            .Setup(r => r.GetWithItemsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetPaginatedAsync_ShouldReturnPaginatedData()
    {
        var product = CreateProduct();
        var order1 = Order.Create(DateTime.Now, "Customer 1");
        order1.AddItem(product, 1);
        var order2 = Order.Create(DateTime.Now, "Customer 2");
        order2.AddItem(product, 2);
        var orders = new List<Order> { order1, order2 };
        _orderRepositoryMock
            .Setup(r => r.GetPaginatedAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((orders.AsEnumerable(), 2));
        var request = new PaginationRequest(1, 10);

        var result = await _sut.GetPaginatedAsync(request);

        result.Data.Should().HaveCount(2);
        result.TotalRecords.Should().Be(2);
        result.CurrentPage.Should().Be(1);
    }

    [Fact]
    public async Task GetPaginatedAsync_ShouldCalculateTotalPagesCorrectly()
    {
        var product = CreateProduct();
        var order = Order.Create(DateTime.Now, "Customer");
        order.AddItem(product, 1);
        _orderRepositoryMock
            .Setup(r => r.GetPaginatedAsync(1, 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Order> { order }.AsEnumerable(), 12));
        var request = new PaginationRequest(1, 5);

        var result = await _sut.GetPaginatedAsync(request);

        result.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task UpdateAsync_WithExistingId_ShouldUpdateData()
    {
        var product = CreateProduct();
        var order = Order.Create(DateTime.Now, "Original");
        order.AddItem(product, 1);
        _orderRepositoryMock
            .Setup(r => r.GetWithItemsAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        var newDate = new DateTime(2026, 6, 15);
        var request = new UpdateOrderRequest(newDate, "Updated");

        var result = await _sut.UpdateAsync(order.Id, request);

        result.CustomerName.Should().Be("Updated");
        result.OrderDate.Should().Be(newDate);
        _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithNonExistingId_ShouldThrowEntityNotFoundException()
    {
        _orderRepositoryMock
            .Setup(r => r.GetWithItemsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);
        var request = new UpdateOrderRequest(DateTime.Now, "New");

        var act = () => _sut.UpdateAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_WithExistingId_ShouldRestoreStockAndRemove()
    {
        var product = CreateProduct(qtd: 7);
        var order = Order.Create(DateTime.Now, "Customer");
        order.AddItem(product, 3);
        _orderRepositoryMock
            .Setup(r => r.GetWithItemsAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _sut.DeleteAsync(order.Id);

        result.Should().BeTrue();
        product.Stock.Value.Should().Be(10);
        _orderRepositoryMock.Verify(r => r.Remove(order), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistingId_ShouldReturnFalse()
    {
        _orderRepositoryMock
            .Setup(r => r.GetWithItemsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var result = await _sut.DeleteAsync(Guid.NewGuid());

        result.Should().BeFalse();
    }
}
