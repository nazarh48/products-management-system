using Products.Domain.Constants;
using Products.Domain.Exceptions;

namespace Products.Domain.Entities;

public sealed class Product
{
    private Product()
    {
        Name = string.Empty;
        SKU = string.Empty;
        Colour = string.Empty;
        Category = string.Empty;
    }

    private Product(
        Guid id,
        string name,
        string sku,
        string colour,
        string category,
        string? description,
        decimal price,
        int stockQuantity,
        bool isActive,
        DateTime createdAtUtc)
    {
        Id = id;
        Name = name;
        SKU = sku;
        Colour = colour;
        Category = category;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
        IsActive = isActive;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string SKU { get; private set; }

    public string Colour { get; private set; }

    public string Category { get; private set; }

    public string? Description { get; private set; }

    public decimal Price { get; private set; }

    public int StockQuantity { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public static Product Create(
        string name,
        string sku,
        string colour,
        string category,
        string? description,
        decimal price,
        int stockQuantity,
        bool isActive,
        DateTime? createdAtUtc = null,
        Guid? id = null)
    {
        Validate(name, sku, colour, category, description, price, stockQuantity);

        return new Product(
            id ?? Guid.NewGuid(),
            name.Trim(),
            sku.Trim().ToUpperInvariant(),
            colour.Trim(),
            category.Trim(),
            string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            price,
            stockQuantity,
            isActive,
            DateTime.SpecifyKind(createdAtUtc ?? DateTime.UtcNow, DateTimeKind.Utc));
    }

    public void Update(
        string name,
        string sku,
        string colour,
        string category,
        string? description,
        decimal price,
        int stockQuantity,
        bool isActive,
        DateTime? updatedAtUtc = null)
    {
        Validate(name, sku, colour, category, description, price, stockQuantity);

        Name = name.Trim();
        SKU = sku.Trim().ToUpperInvariant();
        Colour = colour.Trim();
        Category = category.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        Price = price;
        StockQuantity = stockQuantity;
        IsActive = isActive;
        UpdatedAtUtc = DateTime.SpecifyKind(updatedAtUtc ?? DateTime.UtcNow, DateTimeKind.Utc);
    }

    private static void Validate(
        string name,
        string sku,
        string colour,
        string category,
        string? description,
        decimal price,
        int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > ProductRules.NameMaxLength)
        {
            throw new BusinessRuleException($"Product name is required and must be {ProductRules.NameMaxLength} characters or fewer.");
        }

        if (string.IsNullOrWhiteSpace(sku) || sku.Trim().Length > ProductRules.SkuMaxLength)
        {
            throw new BusinessRuleException($"SKU is required and must be {ProductRules.SkuMaxLength} characters or fewer.");
        }

        if (string.IsNullOrWhiteSpace(colour) || colour.Trim().Length > ProductRules.ColourMaxLength)
        {
            throw new BusinessRuleException($"Colour is required and must be {ProductRules.ColourMaxLength} characters or fewer.");
        }

        if (string.IsNullOrWhiteSpace(category) || category.Trim().Length > ProductRules.CategoryMaxLength)
        {
            throw new BusinessRuleException($"Category is required and must be {ProductRules.CategoryMaxLength} characters or fewer.");
        }

        if (description?.Trim().Length > ProductRules.DescriptionMaxLength)
        {
            throw new BusinessRuleException($"Description must be {ProductRules.DescriptionMaxLength} characters or fewer.");
        }

        if (price <= 0)
        {
            throw new BusinessRuleException("Price must be greater than zero.");
        }

        if (stockQuantity < 0)
        {
            throw new BusinessRuleException("Stock quantity cannot be negative.");
        }
    }
}
