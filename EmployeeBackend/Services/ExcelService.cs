using EmployeeBackend.Data;
using EmployeeBackend.DTOs;
using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;
using EmployeeBackend.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EmployeeBackend.Interfaces;

namespace EmployeeBackend.Services
{
    public class ExcelService : IExcelService
    {
        private readonly IPegawaiRepository _pegawaiRepository;
        private readonly IJabatanRepository _jabatanRepository;
        private readonly ICabangRepository _cabangRepository;

        public ExcelService(IPegawaiRepository pegawaiRepository, IJabatanRepository jabatanRepository, ICabangRepository cabangRepository)
        {
            _pegawaiRepository = pegawaiRepository;
            _jabatanRepository = jabatanRepository;
            _cabangRepository = cabangRepository;
        }

        public async Task<ExcelUploadResult<Pegawai>> UploadPegawaiFromExcel(IFormFile file)
        {
            var result = new ExcelUploadResult<Pegawai>();
            await using var stream = file.OpenReadStream();

            try
            {
                var pegawaiDtos = ExcelUtils.ParseExcelToObjects<PegawaiRequestDto>(stream, file.FileName);

                for (var i = 0; i < pegawaiDtos.Count; i++)
                {
                    var dto = pegawaiDtos[i];
                    var row = i + 2; // Excel row number

                    // Basic validation
                    if (string.IsNullOrWhiteSpace(dto.Nama))
                    {
                        result.FailedImports.Add($"Row {row}: Nama is required.");
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(dto.KodeCabang))
                    {
                        result.FailedImports.Add($"Row {row}: Kode Cabang is required.");
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(dto.KodeJabatan))
                    {
                        result.FailedImports.Add($"Row {row}: Kode Jabatan is required.");
                        continue;
                    }

                    // Check if Cabang and Jabatan exist
                    var cabangExists = await _cabangRepository.GetByIdAsync(dto.KodeCabang);
                    if (cabangExists == null)
                    {
                        result.FailedImports.Add($"Row {row}: Cabang with Kode '{dto.KodeCabang}' not found.");
                        continue;
                    }

                    var jabatanExists = await _jabatanRepository.GetByIdAsync(dto.KodeJabatan);
                    if (jabatanExists == null)
                    {
                        result.FailedImports.Add($"Row {row}: Jabatan with Kode '{dto.KodeJabatan}' not found.");
                        continue;
                    }

                    var pegawai = new Pegawai
                    {
                        Kode = IdGenerator.GenerateId("PGW-", 5),
                        Nama = dto.Nama,
                        Cabang = cabangExists,
                        Jabatan = jabatanExists,
                        TanggalMulaiKontrak = dto.TanggalMulaiKontrak,
                        TanggalHabisKontrak = dto.TanggalHabisKontrak
                    };

                    await _pegawaiRepository.AddAsync(pegawai);
                    await _pegawaiRepository.SaveChangesAsync();

                    result.SuccessfulImports.Add(pegawai);
                }
            }
            catch (Exception ex)
            {
                result.FailedImports.Add($"Error processing Excel file: {ex.Message}");
            }

            return result;
        }

        public async Task<ExcelUploadResult<Jabatan>> UploadJabatanFromExcel(IFormFile file)
        {
            var result = new ExcelUploadResult<Jabatan>();
            await using var stream = file.OpenReadStream();

            try
            {
                var jabatanDtos = ExcelUtils.ParseExcelToObjects<JabatanRequestDto>(stream, file.FileName);

                for (var i = 0; i < jabatanDtos.Count; i++)
                {
                    var dto = jabatanDtos[i];
                    var row = i + 2;

                    if (string.IsNullOrWhiteSpace(dto.Nama))
                    {
                        result.FailedImports.Add($"Row {row}: Nama is required.");
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(dto.Deskripsi))
                    {
                        result.FailedImports.Add($"Row {row}: Deskripsi is required.");
                        continue;
                    }

                    if (await _jabatanRepository.ExistsByNameAsync(dto.Nama))
                    {
                        result.FailedImports.Add($"Row {row}: Jabatan with Nama '{dto.Nama}' already exists.");
                        continue;
                    }

                    result.SuccessfulImports.Add(new Jabatan
                    {
                        Kode = IdGenerator.GenerateId("JBT-", 2),
                        Nama = dto.Nama,
                        Deskripsi = dto.Deskripsi
                    });
                }
            }
            catch (Exception ex)
            {
                result.FailedImports.Add($"Error processing Excel file: {ex.Message}");
            }

            return result;
        }

        public async Task<ExcelUploadResult<Cabang>> UploadCabangFromExcel(IFormFile file)
        {
            var result = new ExcelUploadResult<Cabang>();
            await using var stream = file.OpenReadStream();

            try
            {
                var cabangDtos = ExcelUtils.ParseExcelToObjects<CabangRequestDto>(stream, file.FileName);

                for (var i = 0; i < cabangDtos.Count; i++)
                {
                    var dto = cabangDtos[i];
                    var row = i + 2;

                    if (string.IsNullOrWhiteSpace(dto.Nama))
                    {
                        result.FailedImports.Add($"Row {row}: Nama is required.");
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(dto.Alamat))
                    {
                        result.FailedImports.Add($"Row {row}: Alamat is required.");
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(dto.NomorTelepon))
                    {
                        result.FailedImports.Add($"Row {row}: Nomor Telepon is required.");
                        continue;
                    }

                    if (await _cabangRepository.ExistsByNameAsync(dto.Nama))
                    {
                        result.FailedImports.Add($"Row {row}: Cabang with Nama '{dto.Nama}' already exists.");
                        continue;
                    }

                    result.SuccessfulImports.Add(new Cabang
                    {
                        Kode = IdGenerator.GenerateId("CBG-", 3),
                        Nama = dto.Nama,
                        Alamat = dto.Alamat,
                        NomorTelepon = dto.NomorTelepon
                    });
                }
            }
            catch (Exception ex)
            {
                result.FailedImports.Add($"Error processing Excel file: {ex.Message}");
            }

            return result;
        }

        public async Task<MemoryStream> DownloadPegawaiToExcel()
        {
            var pegawaiList = await _pegawaiRepository.GetAllAsync();
            
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Pegawai");

            // Flattened Headers
            worksheet.Cells[1, 1].Value = "Kode";
            worksheet.Cells[1, 2].Value = "Nama";
            worksheet.Cells[1, 3].Value = "TanggalMulaiKontrak";
            worksheet.Cells[1, 4].Value = "TanggalHabisKontrak";
            worksheet.Cells[1, 5].Value = "KodeCabang";
            worksheet.Cells[1, 6].Value = "NamaCabang";
            worksheet.Cells[1, 7].Value = "AlamatCabang";
            worksheet.Cells[1, 8].Value = "NomorTeleponCabang";
            worksheet.Cells[1, 9].Value = "KodeJabatan";
            worksheet.Cells[1, 10].Value = "NamaJabatan";
            worksheet.Cells[1, 11].Value = "DeskripsiJabatan";

            // Data
            for (int i = 0; i < pegawaiList.Count(); i++)
            {
                var pegawai = pegawaiList.ElementAt(i);
                worksheet.Cells[i + 2, 1].Value = pegawai.Kode;
                worksheet.Cells[i + 2, 2].Value = pegawai.Nama;
                worksheet.Cells[i + 2, 3].Value = pegawai.TanggalMulaiKontrak.ToString("yyyy-MM-dd");
                worksheet.Cells[i + 2, 4].Value = pegawai.TanggalHabisKontrak.ToString("yyyy-MM-dd");
                worksheet.Cells[i + 2, 5].Value = pegawai.Cabang?.Kode;
                worksheet.Cells[i + 2, 6].Value = pegawai.Cabang?.Nama;
                worksheet.Cells[i + 2, 7].Value = pegawai.Cabang?.Alamat;
                worksheet.Cells[i + 2, 8].Value = pegawai.Cabang?.NomorTelepon;
                worksheet.Cells[i + 2, 9].Value = pegawai.Jabatan?.Kode;
                worksheet.Cells[i + 2, 10].Value = pegawai.Jabatan?.Nama;
                worksheet.Cells[i + 2, 11].Value = pegawai.Jabatan?.Deskripsi;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            var stream = new MemoryStream();
            await package.SaveAsAsync(stream);
            stream.Position = 0;

            return stream;
        }

        public async Task<MemoryStream> DownloadJabatanToExcel()
        {
            var jabatan = await _jabatanRepository.GetAllAsync();
            return ExcelUtils.CreateExcelFromObjects(jabatan.ToList(), "Jabatan");
        }

        public async Task<MemoryStream> DownloadCabangToExcel()
        {
            var cabang = await _cabangRepository.GetAllAsync();
            return ExcelUtils.CreateExcelFromObjects(cabang.ToList(), "Cabang");
        }
    }
}
