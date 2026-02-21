using MinimalApi.Application.DTOs.Products;
using MinimalApi.Application.Interfaces;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Exceptions;
using MinimalApi.Domain.Interfaces.Repositories;

namespace MinimalApi.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductResponse> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = Product.Create(
            request.ProductName,
            request.Price,
            request.Quantity,
            request.Amount,
            request.Description
        );

        await _productRepository.AddAsync(product, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(product);
    }

    public async Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : MapToResponse(product);
    }

    public async Task<IEnumerable<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);
        return products.Select(MapToResponse);
    }

    public async Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Product", id);

        product.Update(
            request.ProductName,
            request.Price,
            request.Quantity,
            request.Amount,
            request.Description
        );

        _productRepository.Update(product);
        await _unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(product);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null) return false;

        _productRepository.Remove(product);
        await _unitOfWork.CommitAsync(cancellationToken);
        return true;
    }

    private static ProductResponse MapToResponse(Product product) => new(
        product.Id,
        product.ProductName,
        product.Price.Value,
        product.Stock.Value,
        product.Amount.Value,
        product.Description,
        product.CreatedAt,
        product.UpdatedAt
    );
}
