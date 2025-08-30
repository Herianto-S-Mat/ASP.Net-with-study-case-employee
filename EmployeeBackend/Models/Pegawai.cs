using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EmployeeBackend.Models
{
    [Index(nameof(Kode), IsUnique = true)]
    [Index(nameof(Nama), IsUnique = true)]
    public class Pegawai
    {
        [Key]
        [Required]
        public string Kode { get; set; } = string.Empty;

        [Required]
        public string Nama { get; set; } = string.Empty;

        [Required]
        public string KodeCabang { get; set; } = string.Empty;

        [Required]
        [ForeignKey("KodeCabang")]
        public Cabang Cabang { get; set; } = null!;

        [Required]
        public string KodeJabatan { get; set; } = string.Empty;

        [Required]
        [ForeignKey("KodeJabatan")]
        public Jabatan Jabatan { get; set; } = null!;

        [Required]
        public DateTime TanggalMulaiKontrak { get; set; }

        [Required]
        public DateTime TanggalHabisKontrak { get; set; }
    }
}
