using EmployeeBackend.Data;
using EmployeeBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeBackend.Endpoints;

public static class CabangEndpoints
{
    public static void MapCabangEndpoints(this WebApplication app)
    {
        app.MapGet("/api/cabangs", async (DataContext context) =>
        {
            return await context.Cabangs.ToListAsync();
        });

        app.MapGet("/api/cabangs/{id}", async (DataContext context, string id) =>
        {
            return await context.Cabangs.FindAsync(id) is Cabang cabang
                ? Results.Ok(cabang)
                : Results.NotFound();
        });

        app.MapPost("/api/cabangs", async (DataContext context, Cabang cabang) =>
        {
            context.Cabangs.Add(cabang);
            await context.SaveChangesAsync();
            return Results.Created($"/api/cabangs/{cabang.KodeCabang}", cabang);
        });

        app.MapPut("/api/cabangs/{id}", async (DataContext context, string id, Cabang inputCabang) =>
        {
            var cabang = await context.Cabangs.FindAsync(id);
            if (cabang is null) return Results.NotFound();

            cabang.NamaCabang = inputCabang.NamaCabang;
            cabang.AlamatCabang = inputCabang.AlamatCabang;
            cabang.NomorTeleponCabang = inputCabang.NomorTeleponCabang;

            await context.SaveChangesAsync();
            return Results.NoContent();
        });

        app.MapDelete("/api/cabangs/{id}", async (DataContext context, string id) =>
        {
            var cabang = await context.Cabangs.FindAsync(id);
            if (cabang is null) return Results.NotFound();

            context.Cabangs.Remove(cabang);
            await context.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}
