namespace Products.Application.Products;

public sealed record UpdateProductRequest(
    string Name,
    string SKU,
    string Colour,
    string Category,
    string? Description,
    decimal Price,
    int StockQuantity,
    bool IsActive);
