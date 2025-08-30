using EmployeeBackend.Interfaces;
using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;

namespace EmployeeBackend.Services;

public class PegawaiService : IPegawaiService
{
    private readonly IPegawaiRepository _pegawaiRepository;

    public PegawaiService(IPegawaiRepository pegawaiRepository)
    {
        _pegawaiRepository = pegawaiRepository;
    }

    public async Task<IEnumerable<Pegawai>> GetAllPegawaisAsync()
    {
        return await _pegawaiRepository.GetAllAsync();
    }

    public async Task<Pegawai?> GetPegawaiByIdAsync(string id)
    {
        return await _pegawaiRepository.GetByIdAsync(id);
    }

    public async Task<Pegawai> CreatePegawaiAsync(Pegawai pegawai)
    {
        await _pegawaiRepository.AddAsync(pegawai);
        await _pegawaiRepository.SaveChangesAsync();
        return pegawai;
    }

    public async Task UpdatePegawaiAsync(string id, Pegawai pegawai)
    {
        var existingPegawai = await _pegawaiRepository.GetByIdAsync(id);
        if (existingPegawai == null) throw new Exception("Pegawai not found");

        existingPegawai.NamaPegawai = pegawai.NamaPegawai;
        existingPegawai.KodeCabang = pegawai.KodeCabang;
        existingPegawai.KodeJabatan = pegawai.KodeJabatan;
        existingPegawai.TanggalMulaiKontrak = pegawai.TanggalMulaiKontrak;
        existingPegawai.TanggalHabisKontrak = pegawai.TanggalHabisKontrak;

        _pegawaiRepository.Update(existingPegawai);
        await _pegawaiRepository.SaveChangesAsync();
    }

    public async Task<bool> DeletePegawaiAsync(string id)
    {
        var existingPegawai = await _pegawaiRepository.GetByIdAsync(id);
        if (existingPegawai == null) return false;

        _pegawaiRepository.Delete(existingPegawai);
        await _pegawaiRepository.SaveChangesAsync();
        return true;
    }
}
