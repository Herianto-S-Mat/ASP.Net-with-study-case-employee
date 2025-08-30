using System.ComponentModel.DataAnnotations;

namespace EmployeeBackend.Models
{
    public class Cabang
    {
        [Key]
        public string KodeCabang { get; set; }
        public string NamaCabang { get; set; }
        public string AlamatCabang { get; set; }
        public string NomorTeleponCabang { get; set; }
    }
}
