using Microsoft.AspNetCore.Mvc;
using EmployeeFrontend.Models;
using EmployeeFrontend.Services;
using EmployeeFrontend.DTOs;
using System.Text.Json;

namespace EmployeeFrontend.Controllers
{
    public class CabangController : Controller
    {
        private readonly CabangService _cabangService;
        private readonly IExcelService _excelService;

        public CabangController(CabangService cabangService, IExcelService excelService)
        {
            _cabangService = cabangService;
            _excelService = excelService;
        }

        // GET: Cabang
        public async Task<IActionResult> Index()
        {
            var cabangs = await _cabangService.GetAllCabangsAsync();
            return View(cabangs);
        }

        // GET: Cabang/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Cabang/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nama,Alamat,NomorTelepon")] CabangViewModel cabang)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _cabangService.CreateCabangAsync(cabang);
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
                    ModelState.AddModelError(string.Empty, "An unexpected error occurred while creating Cabang. Please try again.");
                }
            }
            return View(cabang);
        }

        // GET: Cabang/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();

            var cabang = await _cabangService.GetCabangByIdAsync(id);
            if (cabang == null) return NotFound();
            return View(cabang);
        }

        // POST: Cabang/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Kode,Nama,Alamat,NomorTelepon")] CabangViewModel cabang)
        {
            if (id != cabang.Kode)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _cabangService.UpdateCabangAsync(id, cabang);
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
                    ModelState.AddModelError(string.Empty, "An unexpected error occurred while updating Cabang. Please try again.");
                }
            }
            return View(cabang);
        }

        // GET: Cabang/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();

            var cabang = await _cabangService.GetCabangByIdAsync(id);
            if (cabang == null) return NotFound();

            return View(cabang);
        }

        // POST: Cabang/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var success = await _cabangService.DeleteCabangAsync(id);
                if (success)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Error deleting Cabang.");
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
                ModelState.AddModelError(string.Empty, "An unexpected error occurred while deleting Cabang. Please try again.");
            }
            var cabang = await _cabangService.GetCabangByIdAsync(id); // Re-fetch to display on error
            return View(cabang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadExcel(IFormFile file)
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

            var result = await _excelService.UploadCabangExcel(file);
            TempData["UploadResult"] = JsonSerializer.Serialize(result); // Store the result in TempData as JSON
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> DownloadExcel()
        {
            var fileBytes = await _excelService.DownloadCabangExcel();
            if (fileBytes == null || fileBytes.Length == 0)
            {
                TempData["ErrorMessage"] = "No Cabang data to download.";
                return RedirectToAction(nameof(Index));
            }
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Cabang.xlsx");
        }
    }
}
