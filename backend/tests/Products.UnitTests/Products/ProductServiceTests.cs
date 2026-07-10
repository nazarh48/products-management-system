using FluentAssertions;
using FluentValidation;
using Products.Application.Common;
using Products.Application.Interfaces;
using Products.Application.Products;
using Products.Domain.Entities;
using Products.Domain.Exceptions;

namespace Products.UnitTests.Products;

public sealed class ProductServiceTests
{
    private readonly FakeProductRepository _repository = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService(
            _repository,
            new FakeUnitOfWork(),
            new CreateProductRequestValidator(),
            new UpdateProductRequestValidator(),
            new ProductQueryParametersValidator());
    }

    [Fact]
    public async Task CreateProductAsync_Creates_Product()
    {
        var product = await _service.CreateProductAsync(ValidCreate("NEW-100"), CancellationToken.None);

        product.SKU.Should().Be("NEW-100");
        _repository.Products.Should().ContainSingle(item => item.SKU == "NEW-100");
    }

    [Fact]
    public async Task CreateProductAsync_Throws_For_DuplicateSku()
    {
        _repository.Products.Add(Product.Create("Desk Lamp", "DUP-100", "Purple", "Office", null, 25, 4, true));

        var act = () => _service.CreateProductAsync(ValidCreate("DUP-100"), CancellationToken.None);

        await act.Should().ThrowAsync<DuplicateSkuException>();
    }

    [Fact]
    public async Task UpdateProductAsync_Updates_Product()
    {
        var existing = Product.Create("Desk Lamp", "OLD-100", "Purple", "Office", null, 25, 4, true);
        _repository.Products.Add(existing);

        var updated = await _service.UpdateProductAsync(existing.Id, new UpdateProductRequest("Desk Lamp Pro", "NEW-200", "Black", "Office", "Updated", 35, 8, true), CancellationToken.None);

        updated.Name.Should().Be("Desk Lamp Pro");
        updated.SKU.Should().Be("NEW-200");
    }

    [Fact]
    public async Task GetProductAsync_Throws_When_NotFound()
    {
        var act = () => _service.GetProductAsync(Guid.NewGuid(), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetProductsAsync_Filters_Colour_CaseInsensitively()
    {
        _repository.Products.Add(Product.Create("Purple Mug", "PUR-100", "Purple", "Home", null, 10, 5, true));
        _repository.Products.Add(Product.Create("Black Mug", "BLK-100", "Black", "Home", null, 10, 5, true));

        var result = await _service.GetProductsAsync(new ProductQueryParameters { Colour = " purple ", PageSize = 10 }, CancellationToken.None);

        result.Items.Should().ContainSingle().Which.Colour.Should().Be("Purple");
    }

    [Fact]
    public async Task Validation_Rejects_InvalidPrice_And_NegativeStock()
    {
        var act = () => _service.CreateProductAsync(ValidCreate("BAD-100") with { Price = 0, StockQuantity = -1 }, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    private static CreateProductRequest ValidCreate(string sku)
    {
        return new CreateProductRequest("Studio Headphones", sku, "Purple", "Electronics", "Reliable headset", 99.99m, 10, true);
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken) => Task.FromResult(1);
    }

    private sealed class FakeProductRepository : IProductRepository
    {
        public List<Product> Products { get; } = [];

        public Task AddAsync(Product product, CancellationToken cancellationToken)
        {
            Products.Add(product);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Product>>(Products);

        public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(Products.FirstOrDefault(product => product.Id == id));

        public Task<PagedResult<Product>> GetPagedAsync(ProductQueryParameters query, CancellationToken cancellationToken)
        {
            var items = Products.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(query.Colour))
            {
                items = items.Where(product => product.Colour.Equals(query.Colour.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            var list = items.ToList();
            return Task.FromResult(new PagedResult<Product>(list, query.PageNumber, query.PageSize, list.Count));
        }

        public void Remove(Product product) => Products.Remove(product);

        public Task<bool> SkuExistsAsync(string sku, Guid? excludedProductId, CancellationToken cancellationToken)
        {
            return Task.FromResult(Products.Any(product => product.SKU == sku.Trim().ToUpperInvariant() && product.Id != excludedProductId));
        }

        public void Update(Product product)
        {
        }
    }
}
