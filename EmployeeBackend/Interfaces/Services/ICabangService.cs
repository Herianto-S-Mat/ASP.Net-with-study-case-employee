using EmployeeBackend.Models;
using EmployeeBackend.DTOs;

namespace EmployeeBackend.Interfaces.Services;

public interface ICabangService
{
    Task<IEnumerable<CabangResponseDto>> GetAllCabangsAsync();
    Task<CabangResponseDto?> GetCabangByIdAsync(string id);
    Task<CabangResponseDto> CreateCabangAsync(CabangRequestDto cabangRequestDto);
    Task<CabangResponseDto> UpdateCabangAsync(string id, CabangRequestDto cabangRequestDto);
    Task<bool> DeleteCabangAsync(string id);
}
