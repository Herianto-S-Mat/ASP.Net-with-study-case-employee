using EmployeeBackend.Models;

namespace EmployeeBackend.Interfaces.Services;

public interface IPegawaiService
{
    Task<IEnumerable<Pegawai>> GetAllPegawaisAsync();
    Task<Pegawai?> GetPegawaiByIdAsync(string id);
    Task<Pegawai> CreatePegawaiAsync(Pegawai pegawai);
    Task UpdatePegawaiAsync(string id, Pegawai pegawai);
    Task<bool> DeletePegawaiAsync(string id);
}
