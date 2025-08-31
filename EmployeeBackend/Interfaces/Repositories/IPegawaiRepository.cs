using EmployeeBackend.Models;

namespace EmployeeBackend.Interfaces;

public interface IPegawaiRepository : IRepository<Pegawai>
{
    Task<bool> ExistsAsync(string kode);
    Task<bool> ExistsByNameAsync(string nama, string? excludeId = null);
}
