using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class VaccinationRecordsController : Controller
    {
        private readonly IVaccinationRecordService _service;
        private readonly IMapper _mapper;

        public VaccinationRecordsController(
            IVaccinationRecordService service,
            IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(string? statusFilter)
        {
            var data = await _service.GetAllAsync();
            var model = _mapper.Map<IEnumerable<VaccinationRecordViewModel>>(data);

            if (!string.IsNullOrEmpty(statusFilter))
                model = model.Where(r => r.Status == statusFilter);

            ViewBag.StatusFilter = statusFilter;
            ViewBag.Statuses = new[] { "Pending", "Completed", "Missed" };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();

            ViewBag.Statuses = new[] { "Pending", "Completed", "Missed" };
            return View(_mapper.Map<VaccinationRecordViewModel>(dto));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, string status, string? givenBy, string? batchNumber)
        {
            await _service.MarkAsCompletedAsync(
                id, DateTime.Today, givenBy ?? "", batchNumber);

            // أو لو الـ status مش Completed بس:
            var dto = await _service.GetByIdAsync(id);
            if (dto != null)
            {
                dto.Status = status;
                dto.GivenBy = givenBy;
                dto.BatchNumber = batchNumber;
                await _service.UpdateAsync(dto);
            }

            TempData["Success"] = "Record updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return View(_mapper.Map<VaccinationRecordViewModel>(dto));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            TempData["Success"] = "Record deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
