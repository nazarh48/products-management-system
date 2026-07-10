using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Products.Domain.Constants;
using Products.Domain.Entities;

namespace Products.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(product => product.Id);
        builder.Property(product => product.Name).HasMaxLength(ProductRules.NameMaxLength).IsRequired();
        builder.Property(product => product.SKU).HasMaxLength(ProductRules.SkuMaxLength).IsRequired();
        builder.Property(product => product.Colour).HasMaxLength(ProductRules.ColourMaxLength).IsRequired();
        builder.Property(product => product.Category).HasMaxLength(ProductRules.CategoryMaxLength).IsRequired();
        builder.Property(product => product.Description).HasMaxLength(ProductRules.DescriptionMaxLength);
        builder.Property(product => product.Price).HasPrecision(18, 2);
        builder.Property(product => product.CreatedAtUtc).IsRequired();
        builder.Property(product => product.IsActive).IsRequired();
        builder.HasIndex(product => product.SKU).IsUnique();
        builder.HasIndex(product => product.Colour);
        builder.HasIndex(product => product.Category);
        builder.HasCheckConstraint("CK_Products_Price_Positive", "[Price] > 0");
        builder.HasCheckConstraint("CK_Products_StockQuantity_NonNegative", "[StockQuantity] >= 0");
    }
}
