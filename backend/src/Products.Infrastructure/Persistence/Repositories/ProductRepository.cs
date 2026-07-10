using Microsoft.EntityFrameworkCore;
using Products.Application.Common;
using Products.Application.Interfaces;
using Products.Application.Products;
using Products.Domain.Entities;

namespace Products.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository(AppDbContext dbContext) : IProductRepository
{
    public async Task<PagedResult<Product>> GetPagedAsync(ProductQueryParameters query, CancellationToken cancellationToken)
    {
        var products = dbContext.Products.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Colour))
        {
            var colour = query.Colour.Trim().ToLowerInvariant();
            products = products.Where(product => product.Colour.ToLower() == colour);
        }

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            var category = query.Category.Trim().ToLowerInvariant();
            products = products.Where(product => product.Category.ToLower() == category);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLowerInvariant();
            products = products.Where(product =>
                product.Name.ToLower().Contains(search) ||
                product.SKU.ToLower().Contains(search) ||
                product.Category.ToLower().Contains(search) ||
                product.Colour.ToLower().Contains(search));
        }

        if (query.IsActive.HasValue)
        {
            products = products.Where(product => product.IsActive == query.IsActive.Value);
        }

        products = ApplySorting(products, query.SortBy, query.SortDirection);

        var totalCount = await products.CountAsync(cancellationToken);
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize is < 1 or > 100 ? 10 : query.PageSize;

        var items = await products
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Product>(items, pageNumber, pageSize, totalCount);
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Products.AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.Products.FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
    }

    public Task<bool> SkuExistsAsync(string sku, Guid? excludedProductId, CancellationToken cancellationToken)
    {
        var normalizedSku = sku.Trim().ToUpperInvariant();
        return dbContext.Products.AnyAsync(
            product => product.SKU == normalizedSku && (!excludedProductId.HasValue || product.Id != excludedProductId.Value),
            cancellationToken);
    }

    public Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        return dbContext.Products.AddAsync(product, cancellationToken).AsTask();
    }

    public void Update(Product product)
    {
        dbContext.Products.Update(product);
    }

    public void Remove(Product product)
    {
        dbContext.Products.Remove(product);
    }

    private static IQueryable<Product> ApplySorting(IQueryable<Product> products, string? sortBy, string? sortDirection)
    {
        var desc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        return (sortBy ?? "createdAtUtc").ToLowerInvariant() switch
        {
            "name" => desc ? products.OrderByDescending(product => product.Name) : products.OrderBy(product => product.Name),
            "sku" => desc ? products.OrderByDescending(product => product.SKU) : products.OrderBy(product => product.SKU),
            "colour" => desc ? products.OrderByDescending(product => product.Colour) : products.OrderBy(product => product.Colour),
            "category" => desc ? products.OrderByDescending(product => product.Category) : products.OrderBy(product => product.Category),
            "price" => desc ? products.OrderByDescending(product => product.Price) : products.OrderBy(product => product.Price),
            "stockquantity" => desc ? products.OrderByDescending(product => product.StockQuantity) : products.OrderBy(product => product.StockQuantity),
            "isactive" => desc ? products.OrderByDescending(product => product.IsActive) : products.OrderBy(product => product.IsActive),
            _ => desc ? products.OrderByDescending(product => product.CreatedAtUtc) : products.OrderBy(product => product.CreatedAtUtc)
        };
    }
}
