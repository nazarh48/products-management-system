namespace Products.Application.Products;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string SKU,
    string Colour,
    string Category,
    string? Description,
    decimal Price,
    int StockQuantity,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);
