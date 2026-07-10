using Products.Application.Common;
using Products.Application.Products;

namespace Products.Application.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(ProductQueryParameters query, CancellationToken cancellationToken);

    Task<ProductDto> GetProductAsync(Guid id, CancellationToken cancellationToken);

    Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken);

    Task<ProductDto> UpdateProductAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken);

    Task DeleteProductAsync(Guid id, CancellationToken cancellationToken);
}
