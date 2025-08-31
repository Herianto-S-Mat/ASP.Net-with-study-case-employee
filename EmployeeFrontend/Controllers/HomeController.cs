using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EmployeeFrontend.Models;
using EmployeeFrontend.Services;

namespace EmployeeFrontend.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly PegawaiService _pegawaiService;
    private readonly CabangService _cabangService;

    private readonly JabatanService _jabatanService;

    public HomeController(
        ILogger<HomeController> logger,
        PegawaiService pegawaiService,
        CabangService cabangService,
        JabatanService jabatanService
    )
    {
        _logger = logger;
        _pegawaiService = pegawaiService;
        _cabangService = cabangService;
        _jabatanService = jabatanService;
    }

    public async Task<IActionResult> Index()
    {
        var home = new HomeViewModel
        {
            Pegawais = await _pegawaiService.GetAllPegawaisAsync(),
            Jabatans = await _jabatanService.GetAllJabatansAsync(),
            Cabangs = await _cabangService.GetAllCabangsAsync(),
        };

        return View(home);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
