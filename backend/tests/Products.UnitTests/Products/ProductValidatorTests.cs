using FluentAssertions;
using Products.Application.Products;

namespace Products.UnitTests.Products;

public sealed class ProductValidatorTests
{
    [Fact]
    public void CreateProductRequestValidator_Accepts_Valid_Request()
    {
        var validator = new CreateProductRequestValidator();
        var request = new CreateProductRequest("Desk Lamp", "OFF-100", "White", "Office", "Adjustable lamp", 39.99m, 10, true);

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ProductQueryParametersValidator_Rejects_Invalid_Paging()
    {
        var validator = new ProductQueryParametersValidator();
        var result = validator.Validate(new ProductQueryParameters { PageNumber = 0, PageSize = 500 });

        result.IsValid.Should().BeFalse();
    }
}
