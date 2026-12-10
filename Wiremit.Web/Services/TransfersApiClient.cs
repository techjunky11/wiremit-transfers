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
            using var response = await _http.GetAsync("/health");
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }
    public async Task<(TransferDto? Transfer, string? Error)> GetTransferByIdAsync(int transferId)
    {
        try
        {
            using var response = await _http.GetAsync($"/transfers/{transferId}");
            if (!response.IsSuccessStatusCode)
            {
                var err = await ReadErrorAsync(response);
                return (null, err ?? "We couldn't find that transfer.");
            }

            var transfer = await response.Content.ReadFromJsonAsync<TransferDto>();
            return (transfer, null);
        }
        catch (HttpRequestException)
        {
            return (null, "We couldn't connect to the transfers service right now.");
        }
        catch (OperationCanceledException)
        {
            return (null, "The request took too long. Please try again.");
        }
    }
    public async Task<(List<CustomerDto> Customers, string? Error)> GetCustomersAsync()
    {
        try
        {
            using var response = await _http.GetAsync("/customers");
            if (!response.IsSuccessStatusCode)
            {
                var err = await ReadErrorAsync(response);
                return ([], err ?? "We couldn't load customers right now.");
            }

            var list = await response.Content.ReadFromJsonAsync<List<CustomerDto>>();
            return (list ?? [], null);
        }
        catch (HttpRequestException)
        {
            return ([], "We couldn't connect to the transfers service right now.");
        }
        catch (OperationCanceledException)
        {
            return ([], "The request took too long. Please try again.");
        }
    }
    public async Task<(List<RecipientDto> Recipients, string? Error)> GetCustomerRecipientsAsync(int customerId)
    {
        try
        {
            using var response = await _http.GetAsync($"/customers/{customerId}/recipients");
            if (!response.IsSuccessStatusCode)
            {
                var err = await ReadErrorAsync(response);
                return ([], err ?? "We couldn't load saved recipients right now.");
            }

            var list = await response.Content.ReadFromJsonAsync<List<RecipientDto>>();
            return (list ?? [], null);
        }
        catch (HttpRequestException)
        {
            return ([], "We couldn't connect to the transfers service right now.");
        }
        catch (OperationCanceledException)
        {
            return ([], "The request took too long. Please try again.");
        }
    }
    public async Task<(List<TransferDto> Transfers, string? Error)> GetCustomerTransfersAsync(
        int customerId,
        string? status = null)
    {
        string url = string.IsNullOrWhiteSpace(status)
            ? $"/customers/{customerId}/transfers"
            : $"/customers/{customerId}/transfers?status={Uri.EscapeDataString(status)}";

        try
        {
            using var response = await _http.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                var err = await ReadErrorAsync(response);
                return ([], err ?? $"Request failed ({(int)response.StatusCode}).");
            }

            var list = await response.Content.ReadFromJsonAsync<List<TransferDto>>();
            return (list ?? [], null);
        }
        catch (HttpRequestException)
        {
            return ([], "We couldn't connect to the transfers service right now.");
        }
        catch (OperationCanceledException)
        {
            return ([], "The request took too long. Please try again.");
        }
    }

    public async Task<(TransferDto? Transfer, string? Error)> CreateTransferAsync(CreateTransferDto request)
    {
        try
        {
            using var response = await _http.PostAsJsonAsync("/transfers", request);
            if (!response.IsSuccessStatusCode)
            {
                var err = await ReadErrorAsync(response);
                return (null, err ?? $"Validation failed ({(int)response.StatusCode}).");
            }

            var created = await response.Content.ReadFromJsonAsync<TransferDto>();
            return (created, null);
        }
        catch (HttpRequestException)
        {
            return (null, "We couldn't connect to the transfers service right now.");
        }
        catch (OperationCanceledException)
        {
            return (null, "The request took too long. Please try again.");
        }
    }

    public async Task<(TransferDto? Transfer, string? Error)> CancelTransferAsync(int transferId)
    {
        try
        {
            using var response = await _http.PatchAsync($"/transfers/{transferId}/cancel", null);
            if (!response.IsSuccessStatusCode)
            {
                var err = await ReadErrorAsync(response);
                return (null, err ?? $"Cancel failed ({(int)response.StatusCode}).");
            }

            var updated = await response.Content.ReadFromJsonAsync<TransferDto>();
            return (updated, null);
        }
        catch (HttpRequestException)
        {
            return (null, "We couldn't connect to the transfers service right now.");
        }
        catch (OperationCanceledException)
        {
            return (null, "The request took too long. Please try again.");
        }
    }

    private static async Task<string?> ReadErrorAsync(HttpResponseMessage response)
    {
        try
        {
            var err = await response.Content.ReadFromJsonAsync<ApiErrorDto>();
            return err?.Error;
        }
        catch
        {
            return null;
        }
    }
}