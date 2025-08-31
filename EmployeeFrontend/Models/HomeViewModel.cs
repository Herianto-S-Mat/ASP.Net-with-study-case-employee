using System.ComponentModel.DataAnnotations;

namespace EmployeeFrontend.Models;

public class HomeViewModel
{
    public IEnumerable<PegawaiViewModel> Pegawais { get; set; } = new List<PegawaiViewModel>();
    public IEnumerable<JabatanViewModel> Jabatans { get; set; } = new List<JabatanViewModel>();
    public IEnumerable<CabangViewModel> Cabangs { get; set; } = new List<CabangViewModel>();
}