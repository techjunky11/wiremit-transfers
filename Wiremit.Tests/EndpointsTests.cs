using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wiremit.Api.Data;
using Wiremit.Api.Models;
using Xunit;

namespace Wiremit.Tests;

public sealed class WiremitWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<WiremitDbContext>));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<WiremitDbContext>(options =>
                options.UseSqlite(_connection));

            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<WiremitDbContext>();
            db.Database.EnsureCreated();

            if (!db.Customers.Any())
            {
                var c1 = new Customer { FullName = "Tendai Moyo" };
                var c2 = new Customer { FullName = "Rumbidzai Chikwanda" };
                db.Customers.AddRange(c1, c2);
                db.SaveChanges();

                db.Recipients.AddRange(
                    new Recipient { CustomerId = c1.Id, FullName = "Rudo" },
                    new Recipient { CustomerId = c2.Id, FullName = "Tatenda" }
                );
                db.SaveChanges();

                db.Transfers.Add(new Transfer
                {
                    CustomerId = c1.Id,
                    RecipientId = db.Recipients.First(r => r.CustomerId == c1.Id).Id,
                    Amount = 100.00m,
                    Fee = 3.00m,
                    Total = 103.00m,
                    Status = "PAID",
                    CreatedAt = DateTime.UtcNow
                });
                db.SaveChanges();
            }
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}

public sealed class EndpointsTests : IClassFixture<WiremitWebApplicationFactory>
{
    private readonly HttpClient _client;

    public EndpointsTests(WiremitWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetHealth_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PostTransfer_ValidAmount_ReturnsCreatedWithFeeAndTotal()
    {
        var request = new CreateTransferRequest(CustomerId: 1, RecipientId: 1, Amount: 100.00m);

        var response = await _client.PostAsJsonAsync("/transfers", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<TransferResponse>();
        Assert.NotNull(body);
        Assert.Equal("PENDING", body.Status);
        Assert.Equal(100.00m, body.Amount);
        Assert.Equal(3.00m, body.Fee);
        Assert.Equal(103.00m, body.Total);
    }

    [Theory]
    [InlineData(5.00)]    // Below $10 minimum
    [InlineData(1500.00)] // Above $1,000 maximum
    public async Task PostTransfer_InvalidAmount_ReturnsBadRequest(decimal invalidAmount)
    {
        var request = new CreateTransferRequest(CustomerId: 1, RecipientId: 1, Amount: invalidAmount);

        var response = await _client.PostAsJsonAsync("/transfers", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostTransfer_RecipientBelongsToDifferentCustomer_ReturnsBadRequest()
    {
        // Customer 1 owns Recipient 1, not Recipient 2 (which belongs to Customer 2)
        var request = new CreateTransferRequest(CustomerId: 1, RecipientId: 2, Amount: 50.00m);

        var response = await _client.PostAsJsonAsync("/transfers", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetTransferById_ExistingTransfer_ReturnsOk()
    {
        var response = await _client.GetAsync("/transfers/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<TransferResponse>();
        Assert.NotNull(body);
        Assert.Equal(1, body.Id);
    }

    [Fact]
    public async Task GetTransferById_MissingTransfer_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/transfers/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CancelTransfer_NonPendingTransfer_ReturnsConflict()
    {
        // Seeded Transfer #1 has status PAID, so cancelling it must return 409 Conflict
        var response = await _client.PatchAsync("/transfers/1/cancel", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
