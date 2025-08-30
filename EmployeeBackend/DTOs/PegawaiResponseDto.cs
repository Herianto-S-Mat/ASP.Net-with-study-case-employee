using EmployeeBackend.DTOs;

namespace EmployeeBackend.DTOs;

public class PegawaiResponseDto
{
    public string Kode { get; set; } = string.Empty;
    public string Nama { get; set; } = string.Empty;
    public CabangResponseDto Cabang { get; set; } = null!;
    public JabatanResponseDto Jabatan { get; set; } = null!;
    public DateTime TanggalMulaiKontrak { get; set; }
    public DateTime TanggalHabisKontrak { get; set; }
}
