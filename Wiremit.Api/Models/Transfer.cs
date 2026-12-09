namespace Wiremit.Api.Models;

public sealed class Transfer
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int RecipientId { get; set; }
    public decimal Amount { get; set; }
    public decimal Fee { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = "PENDING";
    public DateTime CreatedAt { get; set; }
    public Customer Customer { get; set; } = null!;
    public Recipient Recipient { get; set; } = null!;
}