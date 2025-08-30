using EmployeeBackend.Interfaces;
using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;
using EmployeeBackend.DTOs;
using EmployeeBackend.Utils;

namespace EmployeeBackend.Services;

public class JabatanService : IJabatanService
{
    private readonly IJabatanRepository _jabatanRepository;

    public JabatanService(IJabatanRepository jabatanRepository)
    {
        _jabatanRepository = jabatanRepository;
    }

    public async Task<IEnumerable<JabatanResponseDto>> GetAllJabatansAsync()
    {
        var jabatans = await _jabatanRepository.GetAllAsync();
        return jabatans.Select(j => new JabatanResponseDto
        {
            Kode = j.Kode,
            Nama = j.Nama,
            Deskripsi = j.Deskripsi
        });
    }

    public async Task<JabatanResponseDto?> GetJabatanByIdAsync(string id)
    {
        var jabatan = await _jabatanRepository.GetByIdAsync(id);
        if (jabatan == null) return null;

        return new JabatanResponseDto
        {
            Kode = jabatan.Kode,
            Nama = jabatan.Nama,
            Deskripsi = jabatan.Deskripsi
        };
    }

    public async Task<JabatanResponseDto> CreateJabatanAsync(JabatanRequestDto jabatanRequestDto)
    {
        var jabatan = new Jabatan
        {
            Kode = IdGenerator.GenerateId("JBT-", 2), // Generate ID
            Nama = jabatanRequestDto.Nama,
            Deskripsi = jabatanRequestDto.Deskripsi
        };

        await _jabatanRepository.AddAsync(jabatan);
        await _jabatanRepository.SaveChangesAsync();

        return new JabatanResponseDto
        {
            Kode = jabatan.Kode,
            Nama = jabatan.Nama,
            Deskripsi = jabatan.Deskripsi
        };
    }

    public async Task<JabatanResponseDto> UpdateJabatanAsync(string id, JabatanRequestDto jabatanRequestDto)
    {
        var existingJabatan = await _jabatanRepository.GetByIdAsync(id);
        if (existingJabatan == null) throw new Exception("Jabatan not found");

        existingJabatan.Nama = jabatanRequestDto.Nama;
        existingJabatan.Deskripsi = jabatanRequestDto.Deskripsi;

        _jabatanRepository.Update(existingJabatan);
        await _jabatanRepository.SaveChangesAsync();

        return new JabatanResponseDto
        {
            Kode = existingJabatan.Kode,
            Nama = existingJabatan.Nama,
            Deskripsi = existingJabatan.Deskripsi
        };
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
