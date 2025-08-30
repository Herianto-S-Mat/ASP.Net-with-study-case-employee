using EmployeeBackend.Models;
using EmployeeBackend.DTOs;

namespace EmployeeBackend.Interfaces.Services;

public interface IPegawaiService
{
    Task<IEnumerable<PegawaiResponseDto>> GetAllPegawaisAsync();
    Task<PegawaiResponseDto?> GetPegawaiByIdAsync(string id);
    Task<PegawaiResponseDto> CreatePegawaiAsync(PegawaiRequestDto pegawaiRequestDto);
    Task<PegawaiResponseDto> UpdatePegawaiAsync(string id, PegawaiRequestDto pegawaiRequestDto);
    Task<bool> DeletePegawaiAsync(string id);
}
