using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EmployeeBackend.Models
{
    [Index(nameof(Kode), IsUnique = true)]
    [Index(nameof(Nama), IsUnique = true)]
    [Index(nameof(NomorTelepon), IsUnique = true)]
    public class Cabang
    {
        [Key]
        [Required]
        public string Kode { get; set; } = string.Empty;

        [Required]
        public string Nama { get; set; } = string.Empty;

        [Required]
        public string Alamat { get; set; } = string.Empty;

        [Required]
        public string NomorTelepon { get; set; } = string.Empty;
    }
}