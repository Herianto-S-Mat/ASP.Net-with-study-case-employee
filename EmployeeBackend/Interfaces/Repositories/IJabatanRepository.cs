using EmployeeBackend.Models;

namespace EmployeeBackend.Interfaces;

public interface IJabatanRepository : IRepository<Jabatan>
{
    Task<bool> ExistsAsync(string kode);
    Task<bool> ExistsByNameAsync(string nama, string? excludeId = null);
}
