using System.ComponentModel.DataAnnotations;

namespace EmployeeFrontend.Models;

public class CabangViewModel
{
    public string Kode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nama Cabang is required")]
    [MaxLength(100, ErrorMessage = "Nama Cabang cannot be longer than 100 characters")]
    [MinLength(2, ErrorMessage = "Nama Cabang must be at least 2 characters long")]
    public string Nama { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alamat is required")]
    [MaxLength(255, ErrorMessage = "Alamat cannot be longer than 255 characters")]
    public string Alamat { get; set; } = string.Empty;

    [Required(ErrorMessage = "No Telepon is required")]
    [MaxLength(20, ErrorMessage = "No Telepon cannot be longer than 20 characters")]
    [Phone(ErrorMessage = "Invalid phone number format")]
    public string NomorTelepon { get; set; } = string.Empty;
}