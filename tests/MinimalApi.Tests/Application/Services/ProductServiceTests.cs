using FluentAssertions;
using Moq;
using MinimalApi.Application.DTOs.Products;
using MinimalApi.Application.Interfaces;
using MinimalApi.Application.Services;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Exceptions;
using MinimalApi.Domain.Interfaces.Repositories;

namespace MinimalApi.Tests.Application.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _productRepositoryMock = new Mock<IProductRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _sut = new ProductService(_productRepositoryMock.Object, _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ShouldCreateAndReturnResponse()
    {
        var request = new ProductRequest("Notebook", 3500m, 10, 3500m, "Dell Inspiron");
        _productRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product p, CancellationToken _) => p);

        var result = await _sut.CreateAsync(request);

        result.ProductName.Should().Be("Notebook");
        result.Price.Should().Be(3500m);
        result.Quantity.Should().Be(10);
        result.Description.Should().Be("Dell Inspiron");
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateAsync_ShouldAddToRepositoryAndCommit()
    {
        var request = new ProductRequest("Mouse", 50m, 20, 50m, null);
        _productRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product p, CancellationToken _) => p);

        await _sut.CreateAsync(request);

        _productRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(
            u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnResponse()
    {
        var product = Product.Create("Teclado", 200m, 5, 200m, "Mecanico");
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _sut.GetByIdAsync(product.Id);

        result.Should().NotBeNull();
        result!.ProductName.Should().Be("Teclado");
        result.Id.Should().Be(product.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnProductList()
    {
        var products = new List<Product>
        {
            Product.Create("Product A", 100m, 5, 100m),
            Product.Create("Product B", 200m, 10, 200m)
        };
        _productRepositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        var result = await _sut.GetAllAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task UpdateAsync_WithExistingId_ShouldUpdateAndReturn()
    {
        var product = Product.Create("Original", 100m, 5, 100m);
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        var request = new UpdateProductRequest("Updated", 150m, 8, 150m, "New description");

        var result = await _sut.UpdateAsync(product.Id, request);

        result.ProductName.Should().Be("Updated");
        result.Price.Should().Be(150m);
        result.Quantity.Should().Be(8);
        _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithNonExistingId_ShouldThrowEntityNotFoundException()
    {
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);
        var request = new UpdateProductRequest("New", 100m, 5, 100m, null);

        var act = () => _sut.UpdateAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_WithExistingId_ShouldRemoveAndReturnTrue()
    {
        var product = Product.Create("To Delete", 50m, 3, 50m);
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _sut.DeleteAsync(product.Id);

        result.Should().BeTrue();
        _productRepositoryMock.Verify(r => r.Remove(product), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
