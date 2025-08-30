using EmployeeBackend.Data;
using EmployeeBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeBackend.Endpoints;

public static class PegawaiEndpoints
{
    public static void MapPegawaiEndpoints(this WebApplication app)
    {
        app.MapGet("/api/pegawais", async (DataContext context) =>
        {
            return await context.Pegawais.Include(p => p.Cabang).Include(p => p.Jabatan).ToListAsync();
        });

        app.MapGet("/api/pegawais/{id}", async (DataContext context, string id) =>
        {
            return await context.Pegawais.Include(p => p.Cabang).Include(p => p.Jabatan).FirstOrDefaultAsync(p => p.KodePegawai == id) is Pegawai pegawai
                ? Results.Ok(pegawai)
                : Results.NotFound();
        });

        app.MapPost("/api/pegawais", async (DataContext context, Pegawai pegawai) =>
        {
            context.Pegawais.Add(pegawai);
            await context.SaveChangesAsync();
            return Results.Created($"/api/pegawais/{pegawai.KodePegawai}", pegawai);
        });

        app.MapPut("/api/pegawais/{id}", async (DataContext context, string id, Pegawai inputPegawai) =>
        {
            var pegawai = await context.Pegawais.FindAsync(id);
            if (pegawai is null) return Results.NotFound();

            pegawai.NamaPegawai = inputPegawai.NamaPegawai;
            pegawai.KodeCabang = inputPegawai.KodeCabang;
            pegawai.KodeJabatan = inputPegawai.KodeJabatan;
            pegawai.TanggalMulaiKontrak = inputPegawai.TanggalMulaiKontrak;
            pegawai.TanggalHabisKontrak = inputPegawai.TanggalHabisKontrak;

            await context.SaveChangesAsync();
            return Results.NoContent();
        });

        app.MapDelete("/api/pegawais/{id}", async (DataContext context, string id) =>
        {
            var pegawai = await context.Pegawais.FindAsync(id);
            if (pegawai is null) return Results.NotFound();

            context.Pegawais.Remove(pegawai);
            await context.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}
