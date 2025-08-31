using EmployeeBackend.Interfaces;
using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeBackend.Endpoints
{
    public static class ExcelEndpoints
    {
        public static void MapExcelEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/excel").WithTags("Excel");

            group.MapPost("/upload/pegawai", async (IFormFile file, IExcelService excelService) =>
            {
                if (file == null || file.Length == 0)
                    return Results.BadRequest("File not provided.");

                var result = await excelService.UploadPegawaiFromExcel(file);
                return Results.Ok(result);
            })
            .Accepts<IFormFile>("multipart/form-data")
            .DisableAntiforgery();

            group.MapPost("/upload/jabatan", async (IFormFile file, IExcelService excelService) =>
            {
                if (file == null || file.Length == 0)
                    return Results.BadRequest("File not provided.");

                var result = await excelService.UploadJabatanFromExcel(file);
                return Results.Ok(result);
            })
            .Accepts<IFormFile>("multipart/form-data")
            .DisableAntiforgery();

            group.MapPost("/upload/cabang", async (IFormFile file, IExcelService excelService) =>
            {
                if (file == null || file.Length == 0)
                    return Results.BadRequest("File not provided.");

                var result = await excelService.UploadCabangFromExcel(file);
                return Results.Ok(result);
            })
            .Accepts<IFormFile>("multipart/form-data")
            .DisableAntiforgery();

            group.MapGet("/download/pegawai", async (IExcelService excelService) =>
            {
                var stream = await excelService.DownloadPegawaiToExcel();
                return Results.File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "pegawai.xlsx");
            });

            group.MapGet("/download/jabatan", async (IExcelService excelService) =>
            {
                var stream = await excelService.DownloadJabatanToExcel();
                return Results.File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "jabatan.xlsx");
            });

            group.MapGet("/download/cabang", async (IExcelService excelService) =>
            {
                var stream = await excelService.DownloadCabangToExcel();
                return Results.File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "cabang.xlsx");
            });
        }
    }
}
