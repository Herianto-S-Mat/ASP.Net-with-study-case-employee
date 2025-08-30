using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;

namespace EmployeeBackend.Endpoints;

public static class PegawaiEndpoints
{
    public static void MapPegawaiEndpoints(this WebApplication app)
    {
        app.MapGet("/api/pegawais", async (IPegawaiService service) =>
        {
            return await service.GetAllPegawaisAsync();
        });

        app.MapGet("/api/pegawais/{id}", async (IPegawaiService service, string id) =>
        {
            var pegawai = await service.GetPegawaiByIdAsync(id);
            return pegawai is not null ? Results.Ok(pegawai) : Results.NotFound();
        });

        app.MapPost("/api/pegawais", async (IPegawaiService service, Pegawai pegawai) =>
        {
            var createdPegawai = await service.CreatePegawaiAsync(pegawai);
            return Results.Created($"/api/pegawais/{createdPegawai.KodePegawai}", createdPegawai);
        });

        app.MapPut("/api/pegawais/{id}", async (IPegawaiService service, string id, Pegawai pegawai) =>
        {
            try
            {
                await service.UpdatePegawaiAsync(id, pegawai);
                return Results.NoContent();
            }
            catch (Exception e)
            {
                return Results.NotFound(e.Message);
            }
        });

        app.MapDelete("/api/pegawais/{id}", async (IPegawaiService service, string id) =>
        {
            var success = await service.DeletePegawaiAsync(id);
            return success ? Results.NoContent() : Results.NotFound();
        });
    }
}

