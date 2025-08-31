using EmployeeBackend.Data;
using EmployeeBackend.Interfaces;
using EmployeeBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeBackend.Repositories;

public class PegawaiRepository : Repository<Pegawai>, IPegawaiRepository
{
    public PegawaiRepository(DataContext context) : base(context)
    {
    }

    public override async Task<IEnumerable<Pegawai>> GetAllAsync()
    {
        return await _context.Pegawais
            .Include(p => p.Cabang)
            .Include(p => p.Jabatan)
            .ToListAsync();
    }

    public override async Task<Pegawai?> GetByIdAsync(object id)
    {
        return await _context.Pegawais
            .Include(p => p.Cabang)
            .Include(p => p.Jabatan)
            .FirstOrDefaultAsync(p => p.Kode == (string)id);
    }

    public async Task<bool> ExistsByNameAsync(string nama, string? excludeId = null)
    {
        return await _context.Pegawais
            .AnyAsync(p => p.Nama == nama && (excludeId == null || p.Kode != excludeId));
    }

    public async Task<bool> ExistsAsync(string kode)
    {
        return await _context.Pegawais.AnyAsync(p => p.Kode == kode);
    }
}
