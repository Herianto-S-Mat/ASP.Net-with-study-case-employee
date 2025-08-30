using EmployeeBackend.Models;
using EmployeeBackend.DTOs;

namespace EmployeeBackend.Interfaces.Services;

public interface IJabatanService
{
    Task<IEnumerable<JabatanResponseDto>> GetAllJabatansAsync();
    Task<JabatanResponseDto?> GetJabatanByIdAsync(string id);
    Task<JabatanResponseDto> CreateJabatanAsync(JabatanRequestDto jabatanRequestDto);
    Task<JabatanResponseDto> UpdateJabatanAsync(string id, JabatanRequestDto jabatanRequestDto);
    Task<bool> DeleteJabatanAsync(string id);
}
