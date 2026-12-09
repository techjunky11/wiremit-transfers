namespace Wiremit.Api.Models;

public sealed class Recipient
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string CountryCode { get; set; } = "ZW";
    public DateTime CreatedAt { get; set; }
    public Customer Customer { get; set; } = null!;
    public List<Transfer> Transfers { get; set; } = [];
}
