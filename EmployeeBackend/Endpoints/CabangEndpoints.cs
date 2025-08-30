using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;

namespace EmployeeBackend.Endpoints;

public static class CabangEndpoints
{
    public static void MapCabangEndpoints(this WebApplication app)
    {
        app.MapGet("/api/cabangs", async (ICabangService service) =>
        {
            return await service.GetAllCabangsAsync();
        });

        app.MapGet("/api/cabangs/{id}", async (ICabangService service, string id) =>
        {
            var cabang = await service.GetCabangByIdAsync(id);
            return cabang is not null ? Results.Ok(cabang) : Results.NotFound();
        });

        app.MapPost("/api/cabangs", async (ICabangService service, Cabang cabang) =>
        {
            var createdCabang = await service.CreateCabangAsync(cabang);
            return Results.Created($"/api/cabangs/{createdCabang.KodeCabang}", createdCabang);
        });

        app.MapPut("/api/cabangs/{id}", async (ICabangService service, string id, Cabang cabang) =>
        {
            try
            {
                await service.UpdateCabangAsync(id, cabang);
                return Results.NoContent();
            }
            catch (Exception e)
            {
                return Results.NotFound(e.Message);
            }
        });

        app.MapDelete("/api/cabangs/{id}", async (ICabangService service, string id) =>
        {
            var success = await service.DeleteCabangAsync(id);
            return success ? Results.NoContent() : Results.NotFound();
        });
    }
}
