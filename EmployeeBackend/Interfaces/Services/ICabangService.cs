using EmployeeBackend.Models;

namespace EmployeeBackend.Interfaces.Services;

public interface ICabangService
{
    Task<IEnumerable<Cabang>> GetAllCabangsAsync();
    Task<Cabang?> GetCabangByIdAsync(string id);
    Task<Cabang> CreateCabangAsync(Cabang cabang);
    Task UpdateCabangAsync(string id, Cabang cabang);
    Task<bool> DeleteCabangAsync(string id);
}
