using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wiremit.Api.Data;
using Wiremit.Api.Models;

namespace Wiremit.Api.Controllers;

[ApiController]
[Route("customers")]
public sealed class CustomersController : ControllerBase
{
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "PENDING",
        "PAID",
        "FAILED",
        "CANCELLED"
    };

    private readonly WiremitDbContext _db;

    public CustomersController(WiremitDbContext db)
    {
        _db = db;
    }

    [HttpGet("{id:int}/transfers")]
    public async Task<IActionResult> GetCustomerTransfers(
        int id,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        string? normalizedStatus = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            normalizedStatus = status.Trim().ToUpperInvariant();
            if (!AllowedStatuses.Contains(normalizedStatus))
            {
                return BadRequest(new ErrorResponse(
                    $"Invalid status '{status}'. Allowed values: PENDING, PAID, FAILED, CANCELLED."));
            }
        }

        bool customerExists = await _db.Customers
            .AnyAsync(c => c.Id == id, cancellationToken);
        if (!customerExists)
        {
            return NotFound(new ErrorResponse($"Customer {id} was not found."));
        }

        var query = _db.Transfers
            .AsNoTracking()
            .Where(t => t.CustomerId == id);

        if (normalizedStatus is not null)
        {
            query = query.Where(t => t.Status == normalizedStatus);
        }

        List<Transfer> transfers = await query
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .ToListAsync(cancellationToken);

        return Ok(transfers.Select(TransfersController.ToResponse).ToList());
    }
}