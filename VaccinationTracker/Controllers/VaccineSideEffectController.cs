using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VaccinationTracker.BLL.DTOs;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Controllers
{
    public class VaccineSideEffectController : Controller
    {
        private readonly IVaccineSideEffectService _service;
        private readonly IMapper _mapper;

        public VaccineSideEffectController(
            IVaccineSideEffectService service,
            IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction(
                    "Index",
                    " VaccineSideEffects",
                    new { area = "Admin" });
            var data = await _service.GetAllAsync();

            return View(
                _mapper.Map<IEnumerable<VaccineSideEffectViewModel>>(data));
        }
    }
}