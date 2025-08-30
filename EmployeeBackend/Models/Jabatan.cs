using System.ComponentModel.DataAnnotations;

namespace EmployeeBackend.Models
{
    public class Jabatan
    {
        [Key]
        public string KodeJabatan { get; set; }
        public string NamaJabatan { get; set; }
        public string DeskripsiJabatan { get; set; }
    }
}
