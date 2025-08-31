using EmployeeFrontend.Models;
using System.Text.Json;

namespace EmployeeFrontend.Services;

public class PegawaiService
{
    private readonly HttpClient _httpClient;

    public PegawaiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("EmployeeApi");
    }

    public async Task<List<PegawaiViewModel>?> GetAllPegawaisAsync()
    {
        var response = await _httpClient.GetAsync("api/pegawais");
        await HandleResponse(response);
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<PegawaiViewModel>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<PegawaiViewModel?> GetPegawaiByIdAsync(string id)
    {
        var response = await _httpClient.GetAsync($"api/pegawais/{id}");
        await HandleResponse(response);
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<PegawaiViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<PegawaiViewModel?> CreatePegawaiAsync(PegawaiViewModel pegawai)
    {
        var jsonContent = new StringContent(JsonSerializer.Serialize(pegawai), System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/pegawais", jsonContent);
        await HandleResponse(response);
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<PegawaiViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<PegawaiViewModel?> UpdatePegawaiAsync(string id, PegawaiViewModel pegawai)
    {
        var jsonContent = new StringContent(JsonSerializer.Serialize(pegawai), System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/pegawais/{id}", jsonContent);
        await HandleResponse(response);
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<PegawaiViewModel>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    private async Task HandleResponse(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"API request failed with status code {response.StatusCode}. Details: {errorContent}");
        }
    }

    public async Task<bool> DeletePegawaiAsync(string id)
    {
        var response = await _httpClient.DeleteAsync($"api/pegawais/{id}");
        return response.IsSuccessStatusCode;
    }
}