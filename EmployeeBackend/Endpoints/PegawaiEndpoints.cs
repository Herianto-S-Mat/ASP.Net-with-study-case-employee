using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;
using EmployeeBackend.Utils;
using EmployeeBackend.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeBackend.Endpoints;

public static class PegawaiEndpoints
{
    public static void MapPegawaiEndpoints(this WebApplication app)
    {
        app.MapGet("/api/pegawais", async (IPegawaiService service) =>
        {
            return Results.Ok(await service.GetAllPegawaisAsync());
        })
        .WithTags("Pegawai");

        app.MapGet("/api/pegawais/{id}", async (IPegawaiService service, string id) =>
        {
            var pegawai = await service.GetPegawaiByIdAsync(id);
            return pegawai is not null ? Results.Ok(pegawai) : Results.NotFound();
        })
        .WithTags("Pegawai");

        app.MapPost("/api/pegawais", async (IPegawaiService service, [FromBody] PegawaiRequestDto pegawaiRequestDto) =>
        {
            if (ValidationHelper.Validate(pegawaiRequestDto) is IResult validationResult) return validationResult;

            var createdPegawai = await service.CreatePegawaiAsync(pegawaiRequestDto);
            return Results.Created($"/api/pegawais/{createdPegawai.Kode}", createdPegawai);
        })
        .WithTags("Pegawai");

        app.MapPut("/api/pegawais/{id}", async (IPegawaiService service, string id, [FromBody] PegawaiRequestDto pegawaiRequestDto) =>
        {
            if (ValidationHelper.Validate(pegawaiRequestDto) is IResult validationResult) return validationResult;

            try
            {
                var updatedPegawai = await service.UpdatePegawaiAsync(id, pegawaiRequestDto);
                return Results.Ok(updatedPegawai);
            }
            catch (Exception e)
            {
                return Results.NotFound(e.Message);
            }
        })
        .WithTags("Pegawai");

        app.MapDelete("/api/pegawais/{id}", async (IPegawaiService service, string id) =>
        {
            var success = await service.DeletePegawaiAsync(id);
            return success ? Results.Ok(id + "deleted successfully") :  Results.Problem(id + "deletion failed");
        })
        .WithTags("Pegawai");
    }
}

