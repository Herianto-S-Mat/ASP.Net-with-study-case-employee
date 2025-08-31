using EmployeeFrontend.Models;
using System.Text.Json;

namespace EmployeeFrontend.Services;

public class CabangService
{
    private readonly HttpClient _httpClient;

    public CabangService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("EmployeeApi");
    }

    public async Task<List<CabangViewModel>?> GetAllCabangsAsync()
    {
        var response = await _httpClient.GetAsync("api/cabangs");
        await HandleResponse(response);
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<CabangViewModel>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<CabangViewModel?> GetCabangByIdAsync(string id)
    {
        var response = await _httpClient.GetAsync($"api/cabangs/{id}");
        await HandleResponse(response);
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<CabangViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<CabangViewModel?> CreateCabangAsync(CabangViewModel cabang)
    {
        var jsonContent = new StringContent(JsonSerializer.Serialize(cabang), System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/cabangs", jsonContent);
        await HandleResponse(response);
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<CabangViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<CabangViewModel?> UpdateCabangAsync(string id, CabangViewModel cabang)
    {
        var jsonContent = new StringContent(JsonSerializer.Serialize(cabang), System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/cabangs/{id}", jsonContent);
        await HandleResponse(response);
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<CabangViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    private async Task HandleResponse(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"API request failed with status code {response.StatusCode}. Details: {errorContent}");
        }
    }

    public async Task<bool> DeleteCabangAsync(string id)
    {
        var response = await _httpClient.DeleteAsync($"api/cabangs/{id}");
        return response.IsSuccessStatusCode;
    }
}