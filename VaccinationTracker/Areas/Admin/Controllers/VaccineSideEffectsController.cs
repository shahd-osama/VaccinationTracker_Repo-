using AutoMapper;
using global::VaccinationTracker.BLL.DTOs;
using global::VaccinationTracker.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VaccinationTracker.BLL.DTOs;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class VaccineSideEffectsController : Controller
    {
        private readonly IVaccineSideEffectService _service;
        private readonly IMapper _mapper;

        public VaccineSideEffectsController(
            IVaccineSideEffectService service,
            IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _service.GetAllAsync();

            return View(
                _mapper.Map<IEnumerable<VaccineSideEffectViewModel>>(data));
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new VaccineSideEffectViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            VaccineSideEffectViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            await _service.AddAsync(
                _mapper.Map<VaccineSideEffectDto>(vm));

            TempData["Success"] =
                "Side effect added successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _service.GetByIdAsync(id);

            if (dto == null)
                return NotFound();

            return View(
                _mapper.Map<VaccineSideEffectViewModel>(dto));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            VaccineSideEffectViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            await _service.UpdateAsync(
                _mapper.Map<VaccineSideEffectDto>(vm));

            TempData["Success"] =
                "Side effect updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var dto = await _service.GetByIdAsync(id);

            if (dto == null)
                return NotFound();

            return View(
                _mapper.Map<VaccineSideEffectViewModel>(dto));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int effectID)
        {
            await _service.DeleteAsync(effectID);

            TempData["Success"] =
                "Side effect deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
 
