using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;
using EmployeeBackend.DTOs;
using Microsoft.AspNetCore.Mvc;
using EmployeeBackend.Utils;

namespace EmployeeBackend.Endpoints;

public static class CabangEndpoints
{
    public static void MapCabangEndpoints(this WebApplication app)
    {
        app.MapGet("/api/cabangs", async (ICabangService service) =>
        {
            return Results.Ok(await service.GetAllCabangsAsync());
        })
        .WithTags("Cabang");

        app.MapGet("/api/cabangs/{id}", async (ICabangService service, string id) =>
        {
            var cabang = await service.GetCabangByIdAsync(id);
            return cabang is not null ? Results.Ok(cabang) : Results.NotFound();
        })
        .WithTags("Cabang");

        app.MapPost("/api/cabangs", async (ICabangService service, [FromBody] CabangRequestDto cabangRequestDto) =>
        {
            if (ValidationHelper.Validate(cabangRequestDto) is IResult validationResult) return validationResult;

            var createdCabang = await service.CreateCabangAsync(cabangRequestDto);
            return Results.Created($"/api/cabangs/{createdCabang.Kode}", createdCabang);
        })
        .WithTags("Cabang");

        app.MapPut("/api/cabangs/{id}", async (ICabangService service, string id, [FromBody] CabangRequestDto cabangRequestDto) =>
        {
            if (ValidationHelper.Validate(cabangRequestDto) is IResult validationResult) return validationResult;

            try
            {
                var updatedCabang = await service.UpdateCabangAsync(id, cabangRequestDto);
                return Results.Ok(updatedCabang);
            }
            catch (Exception e)
            {
                return Results.NotFound(e.Message);
            }
        })
        .WithTags("Cabang");

        app.MapDelete("/api/cabangs/{id}", async (ICabangService service, string id) =>
        {
            var success = await service.DeleteCabangAsync(id);
            return success ? Results.Ok(id + "deleted successfully") :  Results.Problem(id + "deletion failed");
        })
        .WithTags("Cabang");
    }
}
