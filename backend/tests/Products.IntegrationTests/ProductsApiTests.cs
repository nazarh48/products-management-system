using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Products.Application.Auth;
using Products.Application.Common;
using Products.Application.Products;
using Products.IntegrationTests.Infrastructure;

namespace Products.IntegrationTests;

public sealed class ProductsApiTests(ProductsApiFactory factory) : IClassFixture<ProductsApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Health_Works_Anonymously()
    {
        var response = await _client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Products_Returns_401_Without_Jwt()
    {
        var response = await _client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_Returns_Jwt_And_Invalid_Login_Returns_401()
    {
        var valid = await LoginAsync();
        valid.AccessToken.Should().NotBeNullOrWhiteSpace();

        var invalid = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("admin@products.local", "wrong"));
        invalid.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Authenticated_Product_Workflow_Works()
    {
        await AuthorizeAsync();
        var create = new CreateProductRequest("Integration Mouse", $"INT-{Guid.NewGuid():N}"[..12], "Purple", "Gaming", "Created by integration test", 44.25m, 12, true);

        var createResponse = await _client.PostAsJsonAsync("/api/products", create);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        createResponse.Headers.Location.Should().NotBeNull();
        var created = await createResponse.Content.ReadFromJsonAsync<ProductDto>();
        created.Should().NotBeNull();

        var getResponse = await _client.GetAsync($"/api/products/{created!.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var list = await _client.GetFromJsonAsync<PagedResult<ProductDto>>("/api/products");
        list!.Items.Should().NotBeEmpty();

        var colour = await _client.GetFromJsonAsync<PagedResult<ProductDto>>("/api/products?colour=purple");
        colour!.Items.Should().OnlyContain(product => product.Colour.Equals("Purple", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Validation_Duplicate_And_NotFound_StatusCodes_Are_Correct()
    {
        await AuthorizeAsync();
        var invalid = await _client.PostAsJsonAsync("/api/products", new CreateProductRequest("", "", "", "", null, 0, -1, true));
        invalid.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var sku = $"DUP-{Guid.NewGuid():N}"[..12];
        var command = new CreateProductRequest("Duplicate Test", sku, "Purple", "Office", null, 10, 3, true);
        (await _client.PostAsJsonAsync("/api/products", command)).StatusCode.Should().Be(HttpStatusCode.Created);
        var duplicate = await _client.PostAsJsonAsync("/api/products", command);
        duplicate.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var missing = await _client.GetAsync($"/api/products/{Guid.NewGuid()}");
        missing.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private async Task AuthorizeAsync()
    {
        var auth = await LoginAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
    }

    private async Task<AuthResponse> LoginAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("admin@products.local", "Admin123!"));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
    }
}
