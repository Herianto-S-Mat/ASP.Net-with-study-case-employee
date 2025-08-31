using Microsoft.AspNetCore.Mvc;
using EmployeeFrontend.Models;
using EmployeeFrontend.Services;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeFrontend.Controllers;

public class PegawaiController : Controller
{
    private readonly PegawaiService _pegawaiService;
    private readonly CabangService _cabangService;
    private readonly JabatanService _jabatanService;

    public PegawaiController(PegawaiService pegawaiService, CabangService cabangService, JabatanService jabatanService)
    {
        _pegawaiService = pegawaiService;
        _cabangService = cabangService;
        _jabatanService = jabatanService;
    }

    // GET: Pegawai
    public async Task<IActionResult> Index()
    {
        var pegawais = await _pegawaiService.GetAllPegawaisAsync();
        return View(pegawais);
    }

    // GET: Pegawai/Create
    public async Task<IActionResult> Create()
    {
        await PopulateDropdowns();
        return View();
    }

    // POST: Pegawai/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nama,KodeCabang,KodeJabatan,TanggalMulaiKontrak,TanggalHabisKontrak")] PegawaiViewModel pegawai)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _pegawaiService.CreatePegawaiAsync(pegawai);
                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException ex)
        {
            string errorMessage = $"Failed to communicate with the API. Please ensure the backend server is running and accessible. Details: {ex.Message}";
            ModelState.AddModelError(string.Empty, errorMessage);
            TempData["ErrorMessage"] = errorMessage;
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, "An unexpected error occurred while deleting Pegawai. Please try again.");
        }
        }
        await PopulateDropdowns();
        return View(pegawai);
    }

    // GET: Pegawai/Edit/5
    public async Task<IActionResult> Edit(string id)
    {
        if (id == null) return NotFound();

        var pegawai = await _pegawaiService.GetPegawaiByIdAsync(id);
        if (pegawai == null) return NotFound();

        await PopulateDropdowns(pegawai.KodeCabang, pegawai.KodeJabatan);
        return View(pegawai);
    }

    // POST: Pegawai/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [Bind("Kode,Nama,KodeCabang,KodeJabatan,TanggalMulaiKontrak,TanggalHabisKontrak")] PegawaiViewModel pegawai)
    {
        if (id != pegawai.Kode)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                await _pegawaiService.UpdatePegawaiAsync(id, pegawai);
                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException ex)
            {
                string errorMessage = $"Failed to communicate with the API. Please ensure the backend server is running and accessible. Details: {ex.Message}";
                ModelState.AddModelError(string.Empty, errorMessage);
                TempData["ErrorMessage"] = errorMessage;
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An unexpected error occurred while updating Pegawai. Please try again.");
            }
        }
        await PopulateDropdowns(pegawai.KodeCabang, pegawai.KodeJabatan);
        return View(pegawai);
    }

    // GET: Pegawai/Delete/5
    public async Task<IActionResult> Delete(string id)
    {
        if (id == null) return NotFound();

        var pegawai = await _pegawaiService.GetPegawaiByIdAsync(id);
        if (pegawai == null) return NotFound();

        return View(pegawai);
    }

    // POST: Pegawai/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        try
        {
            var success = await _pegawaiService.DeletePegawaiAsync(id);
            if (success)
            {
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Error deleting Pegawai.");
            }
        }
        catch (HttpRequestException ex)
        {
            ModelState.AddModelError(string.Empty, $"Failed to communicate with the API. Please ensure the backend server is running and accessible. Details: {ex.Message}");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, "An unexpected error occurred while deleting Pegawai. Please try again.");
        }
        var pegawai = await _pegawaiService.GetPegawaiByIdAsync(id); // Re-fetch to display on error
        return View(pegawai);
    }

    private async Task PopulateDropdowns(string? selectedCabang = null, string? selectedJabatan = null)
    {
        var cabangs = await _cabangService.GetAllCabangsAsync();
        var jabatans = await _jabatanService.GetAllJabatansAsync();

        ViewBag.CabangList = new SelectList(cabangs, "Kode", "Nama", selectedCabang);
        ViewBag.JabatanList = new SelectList(jabatans, "Kode", "Nama", selectedJabatan);
    }
}