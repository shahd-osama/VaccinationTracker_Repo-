using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdverseReactionsController : Controller
    {
        private readonly IAdverseReactionService _service;
        private readonly IMapper _mapper;

        public AdverseReactionsController(
            IAdverseReactionService service,
            IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        // GET: Admin/AdverseReactions
        public async Task<IActionResult> Index()
        {
            var data = await _service.GetAllAsync();

            var model = _mapper.Map<IEnumerable<AdverseReactionViewModel>>(data);

            return View(model);
        }

        // GET: Admin/AdverseReactions/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var reaction = await _service.GetByIdAsync(id);

            if (reaction == null)
                return NotFound();

            var model = _mapper.Map<AdverseReactionViewModel>(reaction);

            return View(model);
        }

        // POST: Admin/AdverseReactions/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int reactionID)
        {
            await _service.DeleteAsync(reactionID);

            TempData["Success"] = "Reaction deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}