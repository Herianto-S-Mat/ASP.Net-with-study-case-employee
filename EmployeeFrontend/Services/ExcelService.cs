using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace EmployeeFrontend.Services
{
    public class ExcelService : IExcelService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ExcelService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            // Base address for your backend API
            _httpClient.BaseAddress = new System.Uri("http://localhost:5000/api/"); // TODO: Replace with actual backend API base URL
        }

        public async Task<bool> UploadPegawaiExcel(IFormFile file)
        {
            using (var content = new MultipartFormDataContent())
            {
                var fileContent = new StreamContent(file.OpenReadStream());
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                content.Add(fileContent, "file", file.FileName);

                var token = _httpContextAccessor.HttpContext.Request.Form["__RequestVerificationToken"].ToString();
                content.Add(new StringContent(token), "__RequestVerificationToken");

                var response = await _httpClient.PostAsync("upload/pegawai", content); // TODO: Replace with actual backend endpoint
                return response.IsSuccessStatusCode;
            }
        }

        public async Task<bool> UploadJabatanExcel(IFormFile file)
        {
            using (var content = new MultipartFormDataContent())
            {
                var fileContent = new StreamContent(file.OpenReadStream());
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                content.Add(fileContent, "file", file.FileName);
                
                var token = _httpContextAccessor.HttpContext.Request.Form["__RequestVerificationToken"].ToString();
                content.Add(new StringContent(token), "__RequestVerificationToken");

                var response = await _httpClient.PostAsync("upload/jabatan", content); // TODO: Replace with actual backend endpoint
                return response.IsSuccessStatusCode;
            }
        }

        public async Task<byte[]> DownloadPegawaiExcel()
        {
            var response = await _httpClient.GetAsync("download/pegawai"); // TODO: Replace with actual backend endpoint
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<byte[]> DownloadJabatanExcel()
        {
            var response = await _httpClient.GetAsync("download/jabatan"); // TODO: Replace with actual backend endpoint
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<byte[]> DownloadCabangExcel()
        {
            var response = await _httpClient.GetAsync("download/cabang"); // TODO: Replace with actual backend endpoint
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }
    }
}
