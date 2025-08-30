using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeBackend.Models
{
    public class Pegawai
    {
        [Key]
        public string KodePegawai { get; set; }
        public string NamaPegawai { get; set; }
        public string KodeCabang { get; set; }
        [ForeignKey("KodeCabang")]
        public Cabang Cabang { get; set; }
        public string KodeJabatan { get; set; }
        [ForeignKey("KodeJabatan")]
        public Jabatan Jabatan { get; set; }
        public DateTime TanggalMulaiKontrak { get; set; }
        public DateTime TanggalHabisKontrak { get; set; }
    }
}
