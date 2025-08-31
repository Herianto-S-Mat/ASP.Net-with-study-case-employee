using Microsoft.AspNetCore.Mvc;
using EmployeeFrontend.Models;
using EmployeeFrontend.Services;

namespace EmployeeFrontend.Controllers;

public class JabatanController : Controller
{
    private readonly JabatanService _jabatanService;

    public JabatanController(JabatanService jabatanService)
    {
        _jabatanService = jabatanService;
    }

    // GET: Jabatan
    public async Task<IActionResult> Index()
    {
        var jabatans = await _jabatanService.GetAllJabatansAsync();
        return View(jabatans);
    }

    // GET: Jabatan/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Jabatan/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nama,Deskripsi")] JabatanViewModel jabatan)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _jabatanService.CreateJabatanAsync(jabatan);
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
                ModelState.AddModelError(string.Empty, "An unexpected error occurred while creating Jabatan. Please try again.");
            }
        }
        return View(jabatan);
    }

    // GET: Jabatan/Edit/5
    public async Task<IActionResult> Edit(string id)
    {
        if (id == null) return NotFound();

        var jabatan = await _jabatanService.GetJabatanByIdAsync(id);
        if (jabatan == null) return NotFound();
        return View(jabatan);
    }

    // POST: Jabatan/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [Bind("Kode,Nama,Deskripsi")] JabatanViewModel jabatan)
    {
        if (id != jabatan.Kode)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                await _jabatanService.UpdateJabatanAsync(id, jabatan);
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
                ModelState.AddModelError(string.Empty, "An unexpected error occurred while updating Jabatan. Please try again.");
            }
        }
        return View(jabatan);
    }

    // GET: Jabatan/Delete/5
    public async Task<IActionResult> Delete(string id)
    {
        if (id == null) return NotFound();

        var jabatan = await _jabatanService.GetJabatanByIdAsync(id);
        if (jabatan == null) return NotFound();

        return View(jabatan);
    }

    // POST: Jabatan/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        try
        {
            var success = await _jabatanService.DeleteJabatanAsync(id);
            if (success)
            {
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Error deleting Jabatan.");
            }
        }
        catch (HttpRequestException ex)
        {
            string errorMessage = $"Failed to communicate with the API. Please ensure the backend server is running and accessible. Details: {ex.Message}";
            ModelState.AddModelError(string.Empty, errorMessage);
            TempData["ErrorMessage"] = errorMessage;
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, "An unexpected error occurred while deleting Jabatan. Please try again.");
        }
        var jabatan = await _jabatanService.GetJabatanByIdAsync(id); // Re-fetch to display on error
        return View(jabatan);
    }
}