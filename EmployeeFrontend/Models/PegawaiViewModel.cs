using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeFrontend.Models;

public class PegawaiViewModel
{
    public string Kode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nama Pegawai is required")]
    [MaxLength(100, ErrorMessage = "Nama Pegawai cannot be longer than 100 characters")]
    [MinLength(2, ErrorMessage = "Nama Pegawai must be at least 2 characters long")]
    public string Nama { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kode Cabang is required")]
    public string KodeCabang { get; set; } = string.Empty;
    public CabangViewModel? Cabang { get; set; }

    [Required(ErrorMessage = "Kode Jabatan is required")]
    public string KodeJabatan { get; set; } = string.Empty;
    public JabatanViewModel? Jabatan { get; set; }

    [Required(ErrorMessage = "Tanggal Mulai Kontrak is required")]
    [DataType(DataType.Date)]
    public DateTime TanggalMulaiKontrak { get; set; }

    [Required(ErrorMessage = "Tanggal Habis Kontrak is required")]
    [DataType(DataType.Date)]
    public DateTime TanggalHabisKontrak { get; set; }

    // For dropdowns in Create/Edit views
    public IEnumerable<SelectListItem>? CabangList { get; set; }
    public IEnumerable<SelectListItem>? JabatanList { get; set; }
}