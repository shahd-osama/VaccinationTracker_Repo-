using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Controllers
{
    [Authorize]
    public class AwarenessController : Controller
    {
        private readonly IAwarenessService _service;
        private readonly IMapper _mapper;

        public AwarenessController(IAwarenessService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }
        //Awarenesss
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction(
                    "Index",
                    "Awarenesss",
                    new { area = "Admin" });
            var data = await _service.GetPublishedAsync();
            return View(_mapper.Map<IEnumerable<AwarenessViewModel>>(data));
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();

            return View(_mapper.Map<AwarenessViewModel>(item));
        }
    }
}
