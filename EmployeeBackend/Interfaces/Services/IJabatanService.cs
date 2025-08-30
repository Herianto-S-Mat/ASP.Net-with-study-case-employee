using EmployeeBackend.Models;

namespace EmployeeBackend.Interfaces.Services;

public interface IJabatanService
{
    Task<IEnumerable<Jabatan>> GetAllJabatansAsync();
    Task<Jabatan?> GetJabatanByIdAsync(string id);
    Task<Jabatan> CreateJabatanAsync(Jabatan jabatan);
    Task UpdateJabatanAsync(string id, Jabatan jabatan);
    Task<bool> DeleteJabatanAsync(string id);
}
