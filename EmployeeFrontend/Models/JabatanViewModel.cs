using System.ComponentModel.DataAnnotations;

namespace EmployeeFrontend.Models;

public class JabatanViewModel
{
    public string Kode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nama Jabatan is required")]
    [MaxLength(100, ErrorMessage = "Nama Jabatan cannot be longer than 100 characters")]
    [MinLength(2, ErrorMessage = "Nama Jabatan must be at least 2 characters long")]
    public string Nama { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Deskripsi cannot be longer than 500 characters")]
    public string Deskripsi { get; set; } = string.Empty;
}