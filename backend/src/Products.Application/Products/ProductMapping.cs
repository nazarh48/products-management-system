using Products.Domain.Entities;

namespace Products.Application.Products;

public static class ProductMapping
{
    public static ProductDto ToDto(this Product product)
    {
        return new ProductDto(
            product.Id,
            product.Name,
            product.SKU,
            product.Colour,
            product.Category,
            product.Description,
            product.Price,
            product.StockQuantity,
            product.IsActive,
            product.CreatedAtUtc,
            product.UpdatedAtUtc);
    }
}
