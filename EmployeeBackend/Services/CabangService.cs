using EmployeeBackend.Interfaces;
using EmployeeBackend.Interfaces.Services;
using EmployeeBackend.Models;
using EmployeeBackend.DTOs;
using EmployeeBackend.Utils;

namespace EmployeeBackend.Services;

public class CabangService : ICabangService
{
    private readonly ICabangRepository _cabangRepository;

    public CabangService(ICabangRepository cabangRepository)
    {
        _cabangRepository = cabangRepository;
    }

    public async Task<IEnumerable<CabangResponseDto>> GetAllCabangsAsync()
    {
        var cabangs = await _cabangRepository.GetAllAsync();
        return cabangs.Select(c => new CabangResponseDto
        {
            Kode = c.Kode,
            Nama = c.Nama,
            Alamat = c.Alamat,
            NomorTelepon = c.NomorTelepon
        });
    }

    public async Task<CabangResponseDto?> GetCabangByIdAsync(string id)
    {
        var cabang = await _cabangRepository.GetByIdAsync(id);
        if (cabang == null) return null;

        return new CabangResponseDto
        {
            Kode = cabang.Kode,
            Nama = cabang.Nama,
            Alamat = cabang.Alamat,
            NomorTelepon = cabang.NomorTelepon
        };
    }

    public async Task<CabangResponseDto> CreateCabangAsync(CabangRequestDto cabangRequestDto)
    {
        var cabang = new Cabang
        {
            Kode = IdGenerator.GenerateId("CBG-", 3), // Generate ID
            Nama = cabangRequestDto.Nama,
            Alamat = cabangRequestDto.Alamat,
            NomorTelepon = cabangRequestDto.NomorTelepon
        };

        await _cabangRepository.AddAsync(cabang);
        await _cabangRepository.SaveChangesAsync();

        return new CabangResponseDto
        {
            Kode = cabang.Kode,
            Nama = cabang.Nama,
            Alamat = cabang.Alamat,
            NomorTelepon = cabang.NomorTelepon
        };
    }

    public async Task<CabangResponseDto> UpdateCabangAsync(string id, CabangRequestDto cabangRequestDto)
    {
        var existingCabang = await _cabangRepository.GetByIdAsync(id);
        if (existingCabang == null) throw new Exception("Cabang not found");

        existingCabang.Nama = cabangRequestDto.Nama;
        existingCabang.Alamat = cabangRequestDto.Alamat;
        existingCabang.NomorTelepon = cabangRequestDto.NomorTelepon;

        _cabangRepository.Update(existingCabang);
        await _cabangRepository.SaveChangesAsync();

        return new CabangResponseDto
        {
            Kode = existingCabang.Kode,
            Nama = existingCabang.Nama,
            Alamat = existingCabang.Alamat,
            NomorTelepon = existingCabang.NomorTelepon
        };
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
