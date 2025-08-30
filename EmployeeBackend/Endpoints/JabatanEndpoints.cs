using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;
using EmployeeBackend.DTOs;
using Microsoft.AspNetCore.Mvc;
using EmployeeBackend.Utils;

namespace EmployeeBackend.Endpoints;

public static class JabatanEndpoints
{
    public static void MapJabatanEndpoints(this WebApplication app)
    {
        app.MapGet("/api/jabatans", async (IJabatanService service) =>
        {
            return Results.Ok(await service.GetAllJabatansAsync());
        })
        .WithTags("Jabatan");

        app.MapGet("/api/jabatans/{id}", async (IJabatanService service, string id) =>
        {
            var jabatan = await service.GetJabatanByIdAsync(id);
            return jabatan is not null ? Results.Ok(jabatan) : Results.NotFound();
        })
        .WithTags("Jabatan");

        app.MapPost("/api/jabatans", async (IJabatanService service, [FromBody] JabatanRequestDto jabatanRequestDto) =>
        {
            if (ValidationHelper.Validate(jabatanRequestDto) is IResult validationResult) return validationResult;

            var createdJabatan = await service.CreateJabatanAsync(jabatanRequestDto);
            return Results.Created($"/api/jabatans/{createdJabatan.Kode}", createdJabatan);
        })
        .WithTags("Jabatan");

        app.MapPut("/api/jabatans/{id}", async (IJabatanService service, string id, [FromBody] JabatanRequestDto jabatanRequestDto) =>
{
            // Validasi request
            if (ValidationHelper.Validate(jabatanRequestDto) is IResult validationResult)
                return validationResult;

            // Update Jabatan dan kembalikan hasilnya
            var jabatan = await service.UpdateJabatanAsync(id, jabatanRequestDto);
            return Results.Ok(jabatan);
        })
        .WithTags("Jabatan");

        app.MapDelete("/api/jabatans/{id}", async (IJabatanService service, string id) =>
        {
            var success = await service.DeleteJabatanAsync(id);
            return success ? Results.Ok(id + "deleted successfully") :  Results.Problem(id + "deletion failed");
        })
        .WithTags("Jabatan");
    }
}
