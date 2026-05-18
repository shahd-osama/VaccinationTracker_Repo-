using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VaccinationTracker.BLL.DTOs;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HealthcareProvidersController : Controller
    {
        private readonly IHealthcareProviderService _service;
        private readonly IMapper _mapper;

        public HealthcareProvidersController(IHealthcareProviderService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet] 
        public async Task<IActionResult> Index(string? q, string? type)
        {
            var all = (await _service.GetAllAsync()).ToList();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim().ToLowerInvariant();
                all = all.Where(p =>
                    p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (p.Location?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (p.Specialties?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(type))
                all = all.Where(p => string.Equals(p.Type, type, StringComparison.OrdinalIgnoreCase)).ToList();

            ViewBag.Search = q;
            ViewBag.TypeFilter = type;
            ViewBag.Types = all.Select(p => p.Type).Where(t => !string.IsNullOrWhiteSpace(t)).Distinct().OrderBy(t => t).ToList();

            return View(_mapper.Map<IEnumerable<HealthcareProviderViewModel>>(all));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HealthcareProviderViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                TempData["AdminError"] = "Please fix validation errors.";
                return RedirectToAction(nameof(Index));
            }

            await _service.AddAsync(_mapper.Map<HealthcareProviderDto>(vm));
            TempData["AdminSuccess"] = "Provider added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(HealthcareProviderViewModel vm)
        {
            if (!ModelState.IsValid || vm.ProviderID <= 0)
            {
                TempData["AdminError"] = "Invalid provider data.";
                return RedirectToAction(nameof(Index));
            }

            await _service.UpdateAsync(_mapper.Map<HealthcareProviderDto>(vm));
            TempData["AdminSuccess"] = "Provider updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            TempData["AdminSuccess"] = "Provider deleted.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
    
        public async Task<IActionResult> Details(int id)
        {

            var item = await _service.GetByIdAsync(id);
            if (item is null) return NotFound();
            return View(_mapper.Map<HealthcareProviderViewModel>(item));
        }
    }
}
