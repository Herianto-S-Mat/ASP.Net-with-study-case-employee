using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EmployeeBackend.Models
{
    [Index(nameof(Kode), IsUnique = true)]
    [Index(nameof(Nama), IsUnique = true)]
    public class Jabatan
    {
        [Key]
        [Required]
        public string Kode { get; set; } = string.Empty;

        [Required]
        public string Nama { get; set; } = string.Empty;

        [Required]
        public string Deskripsi { get; set; } = string.Empty;
    }
}
