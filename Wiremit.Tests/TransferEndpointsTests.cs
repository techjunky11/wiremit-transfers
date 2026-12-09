using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Wiremit.Api.Models;
using Xunit;

namespace Wiremit.Tests;

public sealed class TransferEndpointsTests : IAsyncLifetime
{
    private readonly string _tempDbPath;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public TransferEndpointsTests()
    {
        _tempDbPath = Path.Combine(Path.GetTempPath(), $"wiremit-test-{Guid.NewGuid():N}.db");
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_tempDbPath}");
        });
        _client = _factory.CreateClient();
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        if (File.Exists(_tempDbPath))
        {
            File.Delete(_tempDbPath);
        }
    }

    [Fact]
    public async Task GetHealth_ReturnsOkWithStatusOk()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<HealthPayload>();
        Assert.NotNull(payload);
        Assert.Equal("ok", payload!.Status);
    }

    [Fact]
    public async Task PostTransfer_ValidInput_CreatesPendingTransferWithCalculatedFeeAndTotal()
    {
        var request = new CreateTransferRequest(CustomerId: 1, RecipientId: 1, Amount: 100.00m);

        var response = await _client.PostAsJsonAsync("/transfers", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<TransferResponse>();
        Assert.NotNull(created);
        Assert.Equal(1, created!.CustomerId);
        Assert.Equal(1, created.RecipientId);
        Assert.Equal(100.00m, created.Amount);
        Assert.Equal(3.00m, created.Fee);
        Assert.Equal(103.00m, created.Total);
        Assert.Equal("PENDING", created.Status);
    }

    [Fact]
    public async Task PostTransfer_InvalidAmountOrWrongRecipientOwner_ReturnsBadRequest()
    {
        // Amount below $10 minimum
        var lowAmountResponse = await _client.PostAsJsonAsync(
            "/transfers",
            new CreateTransferRequest(CustomerId: 1, RecipientId: 1, Amount: 5.00m));
        Assert.Equal(HttpStatusCode.BadRequest, lowAmountResponse.StatusCode);

        // Recipient 3 belongs to customer 2, not customer 1
        var mismatchedOwnerResponse = await _client.PostAsJsonAsync(
            "/transfers",
            new CreateTransferRequest(CustomerId: 1, RecipientId: 3, Amount: 50.00m));
        Assert.Equal(HttpStatusCode.BadRequest, mismatchedOwnerResponse.StatusCode);
    }

    [Fact]
    public async Task PatchCancel_NonPendingTransfer_ReturnsConflict()
    {
        // Seeded transfer 1 is PAID
        var response = await _client.PatchAsync("/transfers/1/cancel", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task GetCustomerTransfers_WithStatusFilter_ReturnsMatchingTransfers()
    {
        var response = await _client.GetAsync("/customers/1/transfers?status=PAID");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var transfers = await response.Content.ReadFromJsonAsync<List<TransferResponse>>();
        Assert.NotNull(transfers);
        Assert.All(transfers!, t =>
        {
            Assert.Equal(1, t.CustomerId);
            Assert.Equal("PAID", t.Status);
        });
    }

    private sealed record HealthPayload(string Status);
}