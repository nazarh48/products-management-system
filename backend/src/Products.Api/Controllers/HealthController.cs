using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Products.Infrastructure.Persistence;

namespace Products.Api.Controllers;

[ApiController]
[Route("[controller]")]
[AllowAnonymous]
public sealed class HealthController(AppDbContext dbContext) : ControllerBase
{
    /// <summary>Returns safe service and database health information.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var databaseHealthy = await dbContext.Database.CanConnectAsync(cancellationToken);

        return Ok(new
        {
            status = databaseHealthy ? "Healthy" : "Degraded",
            service = "Products API",
            database = databaseHealthy ? "Healthy" : "Unavailable",
            timestampUtc = DateTime.UtcNow
        });
    }
}
