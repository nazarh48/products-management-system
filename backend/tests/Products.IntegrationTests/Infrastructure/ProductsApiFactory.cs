using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Products.Infrastructure.Auth;
using System.Text;

namespace Products.IntegrationTests.Infrastructure;

public sealed class ProductsApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"ProductsManagementTestDb_{Guid.NewGuid():N}";
    private const string Issuer = "ProductsManagementSystem.Tests";
    private const string Audience = "ProductsManagementSystem.Tests.Client";
    private const string Secret = "integration-test-products-management-system-secret-key";

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = $"Server=(localdb)\\MSSQLLocalDB;Database={_databaseName};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True",
                ["Jwt:Issuer"] = Issuer,
                ["Jwt:Audience"] = Audience,
                ["Jwt:Secret"] = Secret,
                ["Jwt:ExpirationMinutes"] = "60"
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.Configure<JwtOptions>(options =>
            {
                options.Issuer = Issuer;
                options.Audience = Audience;
                options.Secret = Secret;
                options.ExpirationMinutes = 60;
            });

            services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = Issuer,
                    ValidAudience = Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)),
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });
        });
    }
}
