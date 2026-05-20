using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AppointmentsController : Controller
    {
        private readonly IAppointmentService _service;
        private readonly IMapper _mapper;

        public AppointmentsController(
            IAppointmentService service,
            IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        // GET: Admin/Appointments
        public async Task<IActionResult> Index(string? statusFilter)
        {
            var data = await _service.GetAllAsync();
            var model = _mapper.Map<IEnumerable<AppointmentViewModel>>(data);

            if (!string.IsNullOrEmpty(statusFilter))
                model = model.Where(a => a.Status == statusFilter);

            ViewBag.StatusFilter = statusFilter;
            ViewBag.Statuses = new[] { "Pending", "Scheduled", "Confirmed", "Completed", "Cancelled" };

            return View(model);
        }

        // GET: Admin/Appointments/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();

            ViewBag.Statuses = new[] { "Pending", "Scheduled", "Confirmed", "Completed", "Cancelled" };
            return View(_mapper.Map<AppointmentViewModel>(dto));
        }

        // POST: Admin/Appointments/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string status)
        {
            await _service.UpdateStatusAsync(id, status);
            TempData["Success"] = "Appointment status updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Appointments/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();

            return View(_mapper.Map<AppointmentViewModel>(dto));
        }

        // POST: Admin/Appointments/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            TempData["Success"] = "Appointment deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}