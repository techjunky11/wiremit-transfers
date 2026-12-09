namespace Wiremit.Web.Models;

public sealed record CreateTransferDto(int CustomerId, int RecipientId, decimal Amount);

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

public sealed record ApiErrorDto(string Error);