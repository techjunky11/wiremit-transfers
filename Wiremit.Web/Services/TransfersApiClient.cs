using System.Net.Http.Json;
using Wiremit.Web.Models;

namespace Wiremit.Web.Services;

public sealed class TransfersApiClient
{
    private readonly HttpClient _http;

    public TransfersApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<bool> IsHealthyAsync()
    {
        try
        {
            var response = await _http.GetAsync("/health");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<(List<TransferDto> Transfers, string? Error)> GetCustomerTransfersAsync(
        int customerId,
        string? status = null)
    {
        string url = string.IsNullOrWhiteSpace(status)
            ? $"/customers/{customerId}/transfers"
            : $"/customers/{customerId}/transfers?status={Uri.EscapeDataString(status)}";

        var response = await _http.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadFromJsonAsync<ApiErrorDto>();
            return ([], err?.Error ?? $"Request failed ({(int)response.StatusCode}).");
        }

        var list = await response.Content.ReadFromJsonAsync<List<TransferDto>>();
        return (list ?? [], null);
    }

    public async Task<(TransferDto? Transfer, string? Error)> CreateTransferAsync(CreateTransferDto request)
    {
        var response = await _http.PostAsJsonAsync("/transfers", request);
        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadFromJsonAsync<ApiErrorDto>();
            return (null, err?.Error ?? $"Validation failed ({(int)response.StatusCode}).");
        }

        var created = await response.Content.ReadFromJsonAsync<TransferDto>();
        return (created, null);
    }

    public async Task<(TransferDto? Transfer, string? Error)> CancelTransferAsync(int transferId)
    {
        var response = await _http.PatchAsync($"/transfers/{transferId}/cancel", null);
        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadFromJsonAsync<ApiErrorDto>();
            return (null, err?.Error ?? $"Cancel failed ({(int)response.StatusCode}).");
        }

        var updated = await response.Content.ReadFromJsonAsync<TransferDto>();
        return (updated, null);
    }
}