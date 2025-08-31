using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Text.Json;
using EmployeeFrontend.DTOs;
using EmployeeFrontend.Models;

namespace EmployeeFrontend.Services
{
    public class ExcelService : IExcelService
    {
        private readonly HttpClient _httpClient;

        public ExcelService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new System.Uri("http://localhost:5014/api/excel/"); // Assuming backend runs on this address
        }

        public async Task<ExcelUploadResultDto<PegawaiViewModel>> UploadPegawaiExcel(IFormFile file)
        {
            using var content = new MultipartFormDataContent();
            var fileContent = new StreamContent(file.OpenReadStream());
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
            content.Add(fileContent, "file", file.FileName);

            var response = await _httpClient.PostAsync("upload/pegawai", content);
            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<ExcelUploadResultDto<PegawaiViewModel>>(jsonResponse, options) ?? new ExcelUploadResultDto<PegawaiViewModel>();
        }

        public async Task<ExcelUploadResultDto<JabatanViewModel>> UploadJabatanExcel(IFormFile file)
        {
            using var content = new MultipartFormDataContent();
            var fileContent = new StreamContent(file.OpenReadStream());
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
            content.Add(fileContent, "file", file.FileName);

            var response = await _httpClient.PostAsync("upload/jabatan", content);
            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<ExcelUploadResultDto<JabatanViewModel>>(jsonResponse, options) ?? new ExcelUploadResultDto<JabatanViewModel>();
        }

        public async Task<ExcelUploadResultDto<CabangViewModel>> UploadCabangExcel(IFormFile file)
        {
            using var content = new MultipartFormDataContent();
            var fileContent = new StreamContent(file.OpenReadStream());
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
            content.Add(fileContent, "file", file.FileName);

            var response = await _httpClient.PostAsync("upload/cabang", content);
            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<ExcelUploadResultDto<CabangViewModel>>(jsonResponse, options) ?? new ExcelUploadResultDto<CabangViewModel>();
        }

        public async Task<byte[]> DownloadPegawaiExcel()
        {
            var response = await _httpClient.GetAsync("download/pegawai");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<byte[]> DownloadJabatanExcel()
        {
            var response = await _httpClient.GetAsync("download/jabatan");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<byte[]> DownloadCabangExcel()
        {
            var response = await _httpClient.GetAsync("download/cabang");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }
    }
}
