using FluentValidation;
using Products.Domain.Constants;

namespace Products.Application.Products;

public sealed class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(ProductRules.NameMaxLength);
        RuleFor(x => x.SKU).NotEmpty().MaximumLength(ProductRules.SkuMaxLength);
        RuleFor(x => x.Colour).NotEmpty().MaximumLength(ProductRules.ColourMaxLength);
        RuleFor(x => x.Category).NotEmpty().MaximumLength(ProductRules.CategoryMaxLength);
        RuleFor(x => x.Description).MaximumLength(ProductRules.DescriptionMaxLength);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
    }
}

public sealed class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(ProductRules.NameMaxLength);
        RuleFor(x => x.SKU).NotEmpty().MaximumLength(ProductRules.SkuMaxLength);
        RuleFor(x => x.Colour).NotEmpty().MaximumLength(ProductRules.ColourMaxLength);
        RuleFor(x => x.Category).NotEmpty().MaximumLength(ProductRules.CategoryMaxLength);
        RuleFor(x => x.Description).MaximumLength(ProductRules.DescriptionMaxLength);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
    }
}

public sealed class ProductQueryParametersValidator : AbstractValidator<ProductQueryParameters>
{
    private static readonly string[] AllowedSortColumns =
    [
        "name",
        "sku",
        "colour",
        "category",
        "price",
        "stockQuantity",
        "createdAtUtc",
        "isActive"
    ];

    public ProductQueryParametersValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.SortBy)
            .Must(sortBy => string.IsNullOrWhiteSpace(sortBy) || AllowedSortColumns.Contains(sortBy, StringComparer.OrdinalIgnoreCase))
            .WithMessage("SortBy is not supported.");
        RuleFor(x => x.SortDirection)
            .Must(direction => string.IsNullOrWhiteSpace(direction) || direction.Equals("asc", StringComparison.OrdinalIgnoreCase) || direction.Equals("desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("SortDirection must be asc or desc.");
    }
}
