using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeBackend.Models
{
    public class Pegawai
    {
        [Key]
        public string KodePegawai { get; set; } = string.Empty;
        public string NamaPegawai { get; set; } = string.Empty;
        public string KodeCabang { get; set; } = string.Empty;
        [ForeignKey("KodeCabang")]
        public Cabang Cabang { get; set; } = null!;
        public string KodeJabatan { get; set; } = string.Empty;
        [ForeignKey("KodeJabatan")]
        public Jabatan Jabatan { get; set; } = null!;
        public DateTime TanggalMulaiKontrak { get; set; }
        public DateTime TanggalHabisKontrak { get; set; }
    }
}
