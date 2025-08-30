using System.ComponentModel.DataAnnotations;

namespace EmployeeBackend.Models
{
    public class Cabang
    {
        [Key]
        public string KodeCabang { get; set; } = string.Empty;
        public string NamaCabang { get; set; } = string.Empty;
        public string AlamatCabang { get; set; } = string.Empty;
        public string NomorTeleponCabang { get; set; } = string.Empty;
    }
}
