using EmployeeBackend.Data;
using EmployeeBackend.Interfaces;
using EmployeeBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeBackend.Repositories;

public class CabangRepository : Repository<Cabang>, ICabangRepository
{
    public CabangRepository(DataContext context) : base(context)
    {
    }

    public async Task<bool> ExistsAsync(string kode)
    {
        return await _context.Cabangs.AnyAsync(c => c.Kode == kode);
    }

    public async Task<bool> ExistsByNameAsync(string nama, string? excludeId = null)
    {
        return await _context.Cabangs.AnyAsync(c => c.Nama == nama && (excludeId == null || c.Kode != excludeId));
    }
}
