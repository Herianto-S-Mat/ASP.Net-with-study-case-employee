using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace EmployeeFrontend.Services
{
    public interface IExcelService
    {
        Task<bool> UploadPegawaiExcel(IFormFile file);
        Task<bool> UploadJabatanExcel(IFormFile file);
        Task<byte[]> DownloadPegawaiExcel();
        Task<byte[]> DownloadJabatanExcel();
        Task<byte[]> DownloadCabangExcel();
    }
}
