using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using prog7311_g3_2026_part2_ST10434057.Models;
using prog7311_g3_2026_part2_ST10434057.Models.ViewModels;

namespace prog7311_g3_2026_part2_ST10434057.Services.Api;

public class ApiClientService : IApiClientService
{
    private readonly HttpClient _httpClient;

    public ApiClientService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Client>> GetClientsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Client>>("api/clients") ?? new();
    }

    public async Task<Client?> CreateClientAsync(Client client)
    {
        var response = await _httpClient.PostAsJsonAsync("api/clients", client);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Client>();
    }

    public async Task<List<Contract>> GetContractsAsync(ContractFilterViewModel? filter = null)
    {
        var parameters = new List<string>();

        if (filter?.StartDateFrom != null)
            parameters.Add($"startDateFrom={filter.StartDateFrom:yyyy-MM-dd}");

        if (filter?.StartDateTo != null)
            parameters.Add($"startDateTo={filter.StartDateTo:yyyy-MM-dd}");

        if (filter?.Status != null)
            parameters.Add($"status={(int)filter.Status.Value}");

        var url = parameters.Count == 0
            ? "api/contracts"
            : $"api/contracts?{string.Join("&", parameters)}";

        return await _httpClient.GetFromJsonAsync<List<Contract>>(url) ?? new();
    }

    public async Task<Contract?> GetContractAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/contracts/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Contract>();
    }

    public async Task<Contract?> CreateContractAsync(ContractCreateViewModel model)
    {
        using var content = new MultipartFormDataContent();

        content.Add(new StringContent(model.ClientId.ToString()), nameof(model.ClientId));
        content.Add(new StringContent(model.StartDate.ToString("O")), nameof(model.StartDate));
        content.Add(new StringContent(model.EndDate.ToString("O")), nameof(model.EndDate));
        content.Add(new StringContent(model.ServiceLevel), nameof(model.ServiceLevel));

        await using var stream = model.SignedAgreement.OpenReadStream();
        using var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(
            model.SignedAgreement.ContentType ?? "application/pdf");

        content.Add(fileContent, nameof(model.SignedAgreement), model.SignedAgreement.FileName);

        var response = await _httpClient.PostAsync("api/contracts", content);
        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<Contract>();
    }

    public async Task DeleteClientAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/clients/{id}");

        await EnsureSuccessAsync(response);
    }

    public async Task<Contract?> UpdateContractStatusAsync(int id, ContractStatus status)
    {
        var response = await _httpClient.PatchAsJsonAsync(
            $"api/contracts/{id}/status",
            new { status });

        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Contract>();
    }

    public async Task<Contract?> SignContractAsync(int id, string signedByName)
    {
        var response = await _httpClient.PatchAsJsonAsync(
            $"api/contracts/{id}/sign",
            new { signedByName });

        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Contract>();
    }

    public async Task<(byte[] content, string contentType, string fileName)?> DownloadAgreementAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/contracts/{id}/agreement");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await EnsureSuccessAsync(response);

        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                       ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                       ?? $"contract-{id}-agreement.pdf";

        return (
            await response.Content.ReadAsByteArrayAsync(),
            response.Content.Headers.ContentType?.MediaType ?? "application/pdf",
            fileName);
    }

    public async Task<List<ServiceRequest>> GetServiceRequestsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<ServiceRequest>>("api/service-requests") ?? new();
    }

    public async Task<ServiceRequest?> CreateServiceRequestAsync(ServiceRequestCreateViewModel model)
    {
        var response = await _httpClient.PostAsJsonAsync("api/service-requests", model);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<ServiceRequest>();
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        var body = await response.Content.ReadAsStringAsync();

        try
        {
            var error = JsonSerializer.Deserialize<ApiError>(body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            throw new HttpRequestException(error?.Message ?? $"API request failed with status {(int)response.StatusCode}.");
        }
        catch (JsonException)
        {
            throw new HttpRequestException($"API request failed with status {(int)response.StatusCode}: {body}");
        }
    }

    private sealed class ApiError
    {
        public string? Message { get; set; }
    }
}
