namespace Wiremit.Api.Models;

public sealed record CreateTransferRequest(
    int CustomerId,
    int RecipientId,
    decimal Amount
);
