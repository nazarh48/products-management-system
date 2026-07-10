using FluentValidation;
using Products.Application.Common;
using Products.Application.Interfaces;
using Products.Domain.Entities;
using Products.Domain.Exceptions;

namespace Products.Application.Products;

public sealed class ProductService(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreateProductRequest> createValidator,
    IValidator<UpdateProductRequest> updateValidator,
    IValidator<ProductQueryParameters> queryValidator) : IProductService
{
    public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductQueryParameters query, CancellationToken cancellationToken)
    {
        await queryValidator.ValidateAndThrowAsync(query, cancellationToken);

        var page = await productRepository.GetPagedAsync(query, cancellationToken);
        return new PagedResult<ProductDto>(
            page.Items.Select(product => product.ToDto()).ToList(),
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }

    public async Task<ProductDto> GetProductAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Product", id);

        return product.ToDto();
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);

        if (await productRepository.SkuExistsAsync(request.SKU, null, cancellationToken))
        {
            throw new DuplicateSkuException(request.SKU.Trim().ToUpperInvariant());
        }

        var product = Product.Create(
            request.Name,
            request.SKU,
            request.Colour,
            request.Category,
            request.Description,
            request.Price,
            request.StockQuantity,
            request.IsActive);

        await productRepository.AddAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return product.ToDto();
    }

    public async Task<ProductDto> UpdateProductAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken)
    {
        await updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var product = await productRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Product", id);

        if (await productRepository.SkuExistsAsync(request.SKU, id, cancellationToken))
        {
            throw new DuplicateSkuException(request.SKU.Trim().ToUpperInvariant());
        }

        product.Update(
            request.Name,
            request.SKU,
            request.Colour,
            request.Category,
            request.Description,
            request.Price,
            request.StockQuantity,
            request.IsActive);

        productRepository.Update(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return product.ToDto();
    }

    public async Task DeleteProductAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Product", id);

        productRepository.Remove(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
