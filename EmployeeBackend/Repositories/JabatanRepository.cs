using EmployeeBackend.Data;
using EmployeeBackend.Interfaces;
using EmployeeBackend.Models;

namespace EmployeeBackend.Repositories;

public class JabatanRepository : Repository<Jabatan>, IJabatanRepository
{
    public JabatanRepository(DataContext context) : base(context)
    {
    }
    // Implement specific methods for Jabatan here if needed
}
