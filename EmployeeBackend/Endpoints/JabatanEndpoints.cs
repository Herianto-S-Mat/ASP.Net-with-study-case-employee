using EmployeeBackend.Data;
using EmployeeBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeBackend.Endpoints;

public static class JabatanEndpoints
{
    public static void MapJabatanEndpoints(this WebApplication app)
    {
        app.MapGet("/api/jabatans", async (DataContext context) =>
        {
            return await context.Jabatans.ToListAsync();
        });

        app.MapGet("/api/jabatans/{id}", async (DataContext context, string id) =>
        {
            return await context.Jabatans.FindAsync(id) is Jabatan jabatan
                ? Results.Ok(jabatan)
                : Results.NotFound();
        });

        app.MapPost("/api/jabatans", async (DataContext context, Jabatan jabatan) =>
        {
            context.Jabatans.Add(jabatan);
            await context.SaveChangesAsync();
            return Results.Created($"/api/jabatans/{jabatan.KodeJabatan}", jabatan);
        });

        app.MapPut("/api/jabatans/{id}", async (DataContext context, string id, Jabatan inputJabatan) =>
        {
            var jabatan = await context.Jabatans.FindAsync(id);
            if (jabatan is null) return Results.NotFound();

            jabatan.NamaJabatan = inputJabatan.NamaJabatan;
            jabatan.DeskripsiJabatan = inputJabatan.DeskripsiJabatan;

            await context.SaveChangesAsync();
            return Results.NoContent();
        });

        app.MapDelete("/api/jabatans/{id}", async (DataContext context, string id) =>
        {
            var jabatan = await context.Jabatans.FindAsync(id);
            if (jabatan is null) return Results.NotFound();

            context.Jabatans.Remove(jabatan);
            await context.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}
