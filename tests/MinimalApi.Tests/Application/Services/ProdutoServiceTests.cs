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
    public async Task CreateAsync_WithValidData_ShouldCreateAndReturnResponse()
    {
        var request = new ProdutoRequest("Notebook", 3500m, 10, 3500m, "Dell Inspiron");
        _produtoRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto p, CancellationToken _) => p);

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
        var request = new ProdutoRequest("Mouse", 50m, 20, 50m, null);
        _produtoRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto p, CancellationToken _) => p);

        await _sut.CreateAsync(request);

        _produtoRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(
            u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnResponse()
    {
        var produto = Produto.Create("Teclado", 200m, 5, 200m, "Mecanico");
        _produtoRepositoryMock
            .Setup(r => r.GetByIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        var result = await _sut.GetByIdAsync(produto.Id);

        result.Should().NotBeNull();
        result!.ProductName.Should().Be("Teclado");
        result.Id.Should().Be(produto.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        _produtoRepositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnProductList()
    {
        var produtos = new List<Produto>
        {
            Produto.Create("Product A", 100m, 5, 100m),
            Produto.Create("Product B", 200m, 10, 200m)
        };
        _produtoRepositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(produtos);

        var result = await _sut.GetAllAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task UpdateAsync_WithExistingId_ShouldUpdateAndReturn()
    {
        var produto = Produto.Create("Original", 100m, 5, 100m);
        _produtoRepositoryMock
            .Setup(r => r.GetByIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);
        var request = new AtualizarProdutoRequest("Updated", 150m, 8, 150m, "New description");

        var result = await _sut.UpdateAsync(produto.Id, request);

        result.ProductName.Should().Be("Updated");
        result.Price.Should().Be(150m);
        result.Quantity.Should().Be(8);
        _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithNonExistingId_ShouldThrowEntityNotFoundException()
    {
        _produtoRepositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);
        var request = new AtualizarProdutoRequest("New", 100m, 5, 100m, null);

        var act = () => _sut.UpdateAsync(Guid.NewGuid(), request);

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_WithExistingId_ShouldRemoveAndReturnTrue()
    {
        var produto = Produto.Create("To Delete", 50m, 3, 50m);
        _produtoRepositoryMock
            .Setup(r => r.GetByIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        var result = await _sut.DeleteAsync(produto.Id);

        result.Should().BeTrue();
        _produtoRepositoryMock.Verify(r => r.Remove(produto), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
