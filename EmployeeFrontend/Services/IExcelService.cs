using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using EmployeeFrontend.DTOs;
using EmployeeFrontend.Models;

namespace EmployeeFrontend.Services
{
    public interface IExcelService
    {
        Task<ExcelUploadResultDto<PegawaiViewModel>> UploadPegawaiExcel(IFormFile file);
        Task<ExcelUploadResultDto<JabatanViewModel>> UploadJabatanExcel(IFormFile file);
        Task<ExcelUploadResultDto<CabangViewModel>> UploadCabangExcel(IFormFile file);
        Task<byte[]> DownloadPegawaiExcel();
        Task<byte[]> DownloadJabatanExcel();
        Task<byte[]> DownloadCabangExcel();
    }
}
