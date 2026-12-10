namespace Wiremit.Web.Models;

public sealed record TransferDto(
    int Id,
    int CustomerId,
    int RecipientId,
    decimal Amount,
    decimal Fee,
    decimal Total,
    string Status,
    DateTime CreatedAt
);
