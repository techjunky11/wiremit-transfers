using Microsoft.AspNetCore.Mvc;
using Wiremit.Api.Data;

namespace Wiremit.Api.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController : ControllerBase
{
    private readonly WiremitDbContext _db;

    public HealthController(WiremitDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetHealth(CancellationToken cancellationToken)
    {
        try
        {
            bool canConnect = await _db.Database.CanConnectAsync(cancellationToken);
            if (!canConnect)
            {
                return StatusCode(
                    StatusCodes.Status503ServiceUnavailable,
                    new { status = "error", detail = "Database cannot be reached." });
            }

            return Ok(new { status = "ok" });
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new { status = "error", detail = ex.Message });
        }
    }
}