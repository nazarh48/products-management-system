using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Products.IntegrationTests.Infrastructure;

public sealed class ProductsApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"ProductsManagementTestDb_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = $"Server=(localdb)\\MSSQLLocalDB;Database={_databaseName};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True",
                ["Jwt:Issuer"] = "ProductsManagementSystem",
                ["Jwt:Audience"] = "ProductsManagementSystem.Client",
                ["Jwt:Secret"] = "integration-test-products-management-system-secret-key",
                ["Jwt:ExpirationMinutes"] = "60"
            });
        });
    }
}
