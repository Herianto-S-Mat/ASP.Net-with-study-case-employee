using EmployeeBackend.Interfaces;
using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;

namespace EmployeeBackend.Services;

public class JabatanService : IJabatanService
{
    private readonly IJabatanRepository _jabatanRepository;

    public JabatanService(IJabatanRepository jabatanRepository)
    {
        _jabatanRepository = jabatanRepository;
    }

    public async Task<IEnumerable<Jabatan>> GetAllJabatansAsync()
    {
        return await _jabatanRepository.GetAllAsync();
    }

    public async Task<Jabatan?> GetJabatanByIdAsync(string id)
    {
        return await _jabatanRepository.GetByIdAsync(id);
    }

    public async Task<Jabatan> CreateJabatanAsync(Jabatan jabatan)
    {
        await _jabatanRepository.AddAsync(jabatan);
        await _jabatanRepository.SaveChangesAsync();
        return jabatan;
    }

    public async Task UpdateJabatanAsync(string id, Jabatan jabatan)
    {
        var existingJabatan = await _jabatanRepository.GetByIdAsync(id);
        if (existingJabatan == null) throw new Exception("Jabatan not found");

        existingJabatan.NamaJabatan = jabatan.NamaJabatan;
        existingJabatan.DeskripsiJabatan = jabatan.DeskripsiJabatan;

        _jabatanRepository.Update(existingJabatan);
        await _jabatanRepository.SaveChangesAsync();
    }

    public async Task<bool> DeleteJabatanAsync(string id)
    {
        var existingJabatan = await _jabatanRepository.GetByIdAsync(id);
        if (existingJabatan == null) return false;

        _jabatanRepository.Delete(existingJabatan);
        await _jabatanRepository.SaveChangesAsync();
        return true;
    }
}
