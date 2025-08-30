using EmployeeBackend.Interfaces;
using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;

namespace EmployeeBackend.Services;

public class CabangService : ICabangService
{
    private readonly ICabangRepository _cabangRepository;

    public CabangService(ICabangRepository cabangRepository)
    {
        _cabangRepository = cabangRepository;
    }

    public async Task<IEnumerable<Cabang>> GetAllCabangsAsync()
    {
        return await _cabangRepository.GetAllAsync();
    }

    public async Task<Cabang?> GetCabangByIdAsync(string id)
    {
        return await _cabangRepository.GetByIdAsync(id);
    }

    public async Task<Cabang> CreateCabangAsync(Cabang cabang)
    {
        await _cabangRepository.AddAsync(cabang);
        await _cabangRepository.SaveChangesAsync();
        return cabang;
    }

    public async Task UpdateCabangAsync(string id, Cabang cabang)
    {
        var existingCabang = await _cabangRepository.GetByIdAsync(id);
        if (existingCabang == null) throw new Exception("Cabang not found");

        existingCabang.NamaCabang = cabang.NamaCabang;
        existingCabang.AlamatCabang = cabang.AlamatCabang;
        existingCabang.NomorTeleponCabang = cabang.NomorTeleponCabang;

        _cabangRepository.Update(existingCabang);
        await _cabangRepository.SaveChangesAsync();
    }

    public async Task<bool> DeleteCabangAsync(string id)
    {
        var existingCabang = await _cabangRepository.GetByIdAsync(id);
        if (existingCabang == null) return false;

        _cabangRepository.Delete(existingCabang);
        await _cabangRepository.SaveChangesAsync();
        return true;
    }
}
