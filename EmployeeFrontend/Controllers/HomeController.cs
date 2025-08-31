using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EmployeeFrontend.Models;
using EmployeeFrontend.Services;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Text.Json;
using EmployeeFrontend.DTOs;

namespace EmployeeFrontend.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly PegawaiService _pegawaiService;
    private readonly CabangService _cabangService;
    private readonly JabatanService _jabatanService;
    private readonly IExcelService _excelService;

    public HomeController(
        ILogger<HomeController> logger,
        PegawaiService pegawaiService,
        CabangService cabangService,
        JabatanService jabatanService,
        IExcelService excelService
    )
    {
        _logger = logger;
        _pegawaiService = pegawaiService;
        _cabangService = cabangService;
        _jabatanService = jabatanService;
        _excelService = excelService;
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadExcel(IFormFile file, string uploadType)
    {
        if (file == null || file.Length == 0)
        {
            TempData["ErrorMessage"] = "Please select a file to upload.";
            return RedirectToAction(nameof(Index));
        }

        if (!file.FileName.EndsWith(".xlsx"))
        {
            TempData["ErrorMessage"] = "Invalid file type. Please upload an .xlsx file.";
            return RedirectToAction(nameof(Index));
        }

        object result = null;
        switch (uploadType)
        {
            case "Pegawai":
                result = await _excelService.UploadPegawaiExcel(file);
                TempData["UploadResultPegawai"] = JsonSerializer.Serialize(result);
                break;
            case "Jabatan":
                result = await _excelService.UploadJabatanExcel(file);
                TempData["UploadResultJabatan"] = JsonSerializer.Serialize(result);
                break;
            case "Cabang":
                result = await _excelService.UploadCabangExcel(file);
                TempData["UploadResultCabang"] = JsonSerializer.Serialize(result);
                break;
            default:
                TempData["ErrorMessage"] = "Invalid upload type.";
                break;
        }

        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}