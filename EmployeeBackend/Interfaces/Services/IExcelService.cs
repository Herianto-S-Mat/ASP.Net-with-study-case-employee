using EmployeeBackend.DTOs;
using EmployeeBackend.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace EmployeeBackend.Interfaces.Services
{
    public interface IExcelService
    {
        Task<ExcelUploadResult<Pegawai>> UploadPegawaiFromExcel(IFormFile file);
        Task<ExcelUploadResult<Jabatan>> UploadJabatanFromExcel(IFormFile file);
        Task<ExcelUploadResult<Cabang>> UploadCabangFromExcel(IFormFile file);
        Task<MemoryStream> DownloadPegawaiToExcel();
        Task<MemoryStream> DownloadJabatanToExcel();
        Task<MemoryStream> DownloadCabangToExcel();
    }
}