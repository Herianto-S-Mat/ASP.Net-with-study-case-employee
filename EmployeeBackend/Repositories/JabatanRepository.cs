using EmployeeBackend.Data;
using EmployeeBackend.Interfaces;
using EmployeeBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeBackend.Repositories;

public class JabatanRepository : Repository<Jabatan>, IJabatanRepository
{
    public JabatanRepository(DataContext context) : base(context)
    {
    }

    public async Task<bool> ExistsAsync(string kode)
    {
        return await _context.Jabatans.AnyAsync(j => j.Kode == kode);
    }

    public async Task<bool> ExistsByNameAsync(string nama, string? excludeId = null)
    {
        return await _context.Jabatans.AnyAsync(j => j.Nama == nama && (excludeId == null || j.Kode != excludeId));
    }
}
