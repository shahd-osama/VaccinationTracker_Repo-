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
    public class AwarenesssController : Controller
    {
        private readonly IAwarenessService _service;
        private readonly IMapper _mapper;

        public AwarenesssController(IAwarenessService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _service.GetAllAsync();
            var model = _mapper.Map<IEnumerable<AwarenessViewModel>>(data);
            return View(model);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AwarenessViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            await _service.CreateAsync(_mapper.Map<AwarenessDto>(vm));
            TempData["Success"] = "Article created.";
            return RedirectToAction(nameof(Index));
        }
        //[HttpPost, ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(AwarenessViewModel vm)
        //{
        //    if (!ModelState.IsValid) return View(vm);

        //    await _service.CreateAsync(_mapper.Map<AwarenessDto>(vm));
        //    TempData["Success"] = "Article created.";
        //    return RedirectToAction(nameof(Index));
        //}

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return View(_mapper.Map<AwarenessViewModel>(dto));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AwarenessViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            await _service.UpdateAsync(_mapper.Map<AwarenessDto>(vm));
            TempData["Success"] = "Article updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return View(_mapper.Map<AwarenessViewModel>(dto));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            TempData["Success"] = "Article deleted.";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();

            return View(_mapper.Map<AwarenessViewModel>(item));
        }
    }
}
