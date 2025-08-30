using System.ComponentModel.DataAnnotations;

namespace EmployeeBackend.Models
{
    public class Jabatan
    {
        [Key]
        public string KodeJabatan { get; set; } = string.Empty;
        public string NamaJabatan { get; set; } = string.Empty;
        public string DeskripsiJabatan { get; set; } = string.Empty;
    }
}
