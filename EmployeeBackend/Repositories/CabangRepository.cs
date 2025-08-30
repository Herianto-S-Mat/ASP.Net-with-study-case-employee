using EmployeeBackend.Data;
using EmployeeBackend.Interfaces;
using EmployeeBackend.Models;

namespace EmployeeBackend.Repositories;

public class CabangRepository : Repository<Cabang>, ICabangRepository
{
    public CabangRepository(DataContext context) : base(context)
    {
    }
    // Implement specific methods for Cabang here if needed
}
