namespace Wiremit.Api.Models;

public sealed class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<Recipient> Recipients { get; set; } = [];
    public List<Transfer> Transfers { get; set; } = [];
}
