using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Controllers
{
    [Authorize]
    public class HealthcareProviderController : Controller
    {
        private readonly IHealthcareProviderService _service;
        private readonly IMapper _mapper;

        public HealthcareProviderController(IHealthcareProviderService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        
        public async Task<IActionResult> Index(string? q)
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("Index", "HealthcareProviders", new { area = "Admin" });

            var all = (await _service.GetAllAsync()).ToList();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(p =>
                    p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (p.Location?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            }

            ViewBag.Search = q;
            return View(_mapper.Map<IEnumerable<HealthcareProviderViewModel>>(all));
        }

        public async Task<IActionResult> Details(int id)
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("Details", "HealthcareProviders", new { area = "Admin" });

            var item = await _service.GetByIdAsync(id);
            if (item is null) return NotFound();
            return View(_mapper.Map<HealthcareProviderViewModel>(item));
        }
    }
}
