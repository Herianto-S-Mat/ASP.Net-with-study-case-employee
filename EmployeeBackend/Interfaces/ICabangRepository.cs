using EmployeeBackend.Models;

namespace EmployeeBackend.Interfaces;

public interface ICabangRepository : IRepository<Cabang>
{
    Task<bool> ExistsAsync(string kode);
    Task<bool> ExistsByNameAsync(string nama, string? excludeId = null);
}
