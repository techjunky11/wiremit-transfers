namespace Wiremit.Web.Models;

public sealed record CreateTransferDto(int CustomerId, int RecipientId, decimal Amount);
