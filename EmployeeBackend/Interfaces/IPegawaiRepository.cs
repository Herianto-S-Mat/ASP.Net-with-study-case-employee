using EmployeeBackend.Models;

namespace EmployeeBackend.Interfaces;

public interface IPegawaiRepository : IRepository<Pegawai>
{
    // Specific methods for Pegawai can be added here later
    Task<bool> ExistsByNameAsync(string nama, string? excludeId = null);
}
