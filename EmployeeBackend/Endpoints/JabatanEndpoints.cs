using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;

namespace EmployeeBackend.Endpoints;

public static class JabatanEndpoints
{
    public static void MapJabatanEndpoints(this WebApplication app)
    {
        app.MapGet("/api/jabatans", async (IJabatanService service) =>
        {
            return await service.GetAllJabatansAsync();
        });

        app.MapGet("/api/jabatans/{id}", async (IJabatanService service, string id) =>
        {
            var jabatan = await service.GetJabatanByIdAsync(id);
            return jabatan is not null ? Results.Ok(jabatan) : Results.NotFound();
        });

        app.MapPost("/api/jabatans", async (IJabatanService service, Jabatan jabatan) =>
        {
            var createdJabatan = await service.CreateJabatanAsync(jabatan);
            return Results.Created($"/api/jabatans/{createdJabatan.KodeJabatan}", createdJabatan);
        });

        app.MapPut("/api/jabatans/{id}", async (IJabatanService service, string id, Jabatan jabatan) =>
        {
            try
            {
                await service.UpdateJabatanAsync(id, jabatan);
                return Results.NoContent();
            }
            catch (Exception e)
            {
                return Results.NotFound(e.Message);
            }
        });

        app.MapDelete("/api/jabatans/{id}", async (IJabatanService service, string id) =>
        {
            var success = await service.DeleteJabatanAsync(id);
            return success ? Results.NoContent() : Results.NotFound();
        });
    }
}
