using Microsoft.AspNetCore.Mvc;
using Wiremit.Api.Data;
using Wiremit.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Wiremit.Api.Controllers;

[ApiController]
[Route("transfers")]
public sealed class TransfersController : ControllerBase
{
    private readonly WiremitDbContext _db;

    public TransfersController(WiremitDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTransfer(
        [FromBody] CreateTransferRequest request,
        CancellationToken cancellationToken)
    {

        //
        if (!FeeCalculator.IsValidAmount(request.Amount))
        {
            return BadRequest(new ErrorResponse(
                $"Amount must be between {FeeCalculator.MinTransferAmount:0.00} and {FeeCalculator.MaxTransferAmount:0.00} USD."));
        }

        bool customerExists = await _db.Customers
            .AnyAsync(c => c.Id == request.CustomerId, cancellationToken);
        if (!customerExists)
        {
            return BadRequest(new ErrorResponse($"Customer {request.CustomerId} does not exist."));
        }

        Customer? sender = await _db.Customers
    .AsNoTracking()
    .FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);
        if (sender is null)
        {
            return BadRequest(new ErrorResponse($"Customer {request.CustomerId} does not exist."));
        }

        Recipient? recipient = await _db.Recipients
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == request.RecipientId, cancellationToken);
        if (recipient is null)
        {
            return BadRequest(new ErrorResponse($"Recipient {request.RecipientId} does not exist."));
        }

        if (recipient.CustomerId != request.CustomerId)
        {
            return BadRequest(new ErrorResponse(
                $"Recipient {request.RecipientId} does not belong to customer {request.CustomerId}."));
        }

        if (string.Equals(sender.FullName.Trim(), recipient.FullName.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new ErrorResponse("Customers cannot send a transfer to themselves."));
        }

        decimal amount = decimal.Round(request.Amount, 2, MidpointRounding.AwayFromZero);
        decimal fee = FeeCalculator.CalculateFee(amount);
        decimal total = FeeCalculator.CalculateTotal(amount, fee);

        var transfer = new Transfer
        {
            CustomerId = request.CustomerId,
            RecipientId = request.RecipientId,
            Amount = amount,
            Fee = fee,
            Total = total,
            Status = "PENDING",
            CreatedAt = DateTime.UtcNow
        };

        _db.Transfers.Add(transfer);
        await _db.SaveChangesAsync(cancellationToken);

        return Created($"/transfers/{transfer.Id}", ToResponse(transfer));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTransferById(int id, CancellationToken cancellationToken)
    {
        Transfer? transfer = await _db.Transfers
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (transfer is null)
        {
            return NotFound(new ErrorResponse($"Transfer {id} was not found."));
        }

        return Ok(ToResponse(transfer));
    }

    [HttpPatch("{id:int}/cancel")]
    public async Task<IActionResult> CancelTransfer(int id, CancellationToken cancellationToken)
    {
        Transfer? transfer = await _db.Transfers
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (transfer is null)
        {
            return NotFound(new ErrorResponse($"Transfer {id} was not found."));
        }

        if (!string.Equals(transfer.Status, "PENDING", StringComparison.OrdinalIgnoreCase))
        {
            return Conflict(new ErrorResponse(
                $"Only PENDING transfers can be cancelled. Current status is {transfer.Status}."));
        }

        transfer.Status = "CANCELLED";
        await _db.SaveChangesAsync(cancellationToken);

        return Ok(ToResponse(transfer));
    }

    internal static TransferResponse ToResponse(Transfer t) => new(
        t.Id,
        t.CustomerId,
        t.RecipientId,
        t.Amount,
        t.Fee,
        t.Total,
        t.Status,
        t.CreatedAt
    );
}