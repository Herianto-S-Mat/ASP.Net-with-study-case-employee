using EmployeeFrontend.Models;
using System.Text.Json;

namespace EmployeeFrontend.Services;

public class JabatanService
{
    private readonly HttpClient _httpClient;

    public JabatanService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("EmployeeApi");
    }

    public async Task<List<JabatanViewModel>?> GetAllJabatansAsync()
    {
        var response = await _httpClient.GetAsync("api/jabatans");
        await HandleResponse(response);
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<JabatanViewModel>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<JabatanViewModel?> GetJabatanByIdAsync(string id)
    {
        var response = await _httpClient.GetAsync($"api/jabatans/{id}");
        await HandleResponse(response);
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<JabatanViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<JabatanViewModel?> CreateJabatanAsync(JabatanViewModel jabatan)
    {
        var jsonContent = new StringContent(JsonSerializer.Serialize(jabatan), System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/jabatans", jsonContent);
        await HandleResponse(response);
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<JabatanViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<JabatanViewModel?> UpdateJabatanAsync(string id, JabatanViewModel jabatan)
    {
        var jsonContent = new StringContent(JsonSerializer.Serialize(jabatan), System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/jabatans/{id}", jsonContent);
        await HandleResponse(response);
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<JabatanViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    private async Task HandleResponse(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"API request failed with status code {response.StatusCode}. Details: {errorContent}");
        }
    }

    public async Task<bool> DeleteJabatanAsync(string id)
    {
        var response = await _httpClient.DeleteAsync($"api/jabatans/{id}");
        return response.IsSuccessStatusCode;
    }
}