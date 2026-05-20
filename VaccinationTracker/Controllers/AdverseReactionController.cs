using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VaccinationTracker.BLL.DTOs;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.DAL.Models;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Controllers
{
    [Authorize]
    public class AdverseReactionController : Controller
    {
        private readonly IAdverseReactionService _service;
        private readonly IChildService _childService;
        private readonly IVaccineService _vaccineService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public AdverseReactionController(
            IAdverseReactionService service,
            IChildService childService,
            IVaccineService vaccineService,
            UserManager<ApplicationUser> userManager,
            IMapper mapper)
        {
            _service = service;
            _childService = childService;
            _vaccineService = vaccineService;
            _userManager = userManager;
            _mapper = mapper;
        }

        // GET: /AdverseReaction/ByChild?childId=5 (اختياري)
        public async Task<IActionResult> ByChild(int? childId)
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction(
                    "Index",
                    "AdverseReactions",
                    new { area = "Admin" });

            var userId = _userManager.GetUserId(User);
            var children = await _childService.GetByParentAsync(userId);

            if (children == null || !children.Any())
            {
                TempData["Error"] = "You don't have any children. Please add a child first.";
                return RedirectToAction("Index", "Child");
            }

            // إذا لم يتم إعطاء childId، خذ أول طفل
            int selectedChildId = childId ?? children.First().ChildID;
            var child = children.FirstOrDefault(c => c.ChildID == selectedChildId);
            if (child == null)
            {
                // إذا أعطى childId لا يخصه، استخدم أول طفل
                selectedChildId = children.First().ChildID;
            }

            var data = await _service.GetByChildAsync(selectedChildId);
            ViewBag.ChildID = selectedChildId;
            ViewBag.Children = new SelectList(children, "ChildID", "Name", selectedChildId);
            return View(_mapper.Map<IEnumerable<AdverseReactionViewModel>>(data));
        }

        // GET: Create
        public async Task<IActionResult> Create(int childId)
        {
            // تحقق من صحة الطفل وصلاحية المستخدم
            var userId = _userManager.GetUserId(User);
            var children = await _childService.GetByParentAsync(userId);
            if (!children.Any(c => c.ChildID == childId))
            {
                return RedirectToAction("ByChild");
            }

            var vaccines = await _vaccineService.GetAllAsync();
            ViewBag.Vaccines = new SelectList(vaccines, "VaccineID", "Name");
            return View(new AdverseReactionViewModel
            {
                ChildID = childId,
                Date = DateOnly.FromDateTime(DateTime.Today)
            });
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdverseReactionViewModel vm)
        {
            // التحقق من وجود الطفل وصلاحية المستخدم
            var userId = _userManager.GetUserId(User);
            var children = await _childService.GetByParentAsync(userId);
            if (!children.Any(c => c.ChildID == vm.ChildID))
            {
                ModelState.AddModelError("", "Invalid child selected.");
                await LoadViewBags();
                return View(vm);
            }

            if (!ModelState.IsValid)
            {
                await LoadViewBags();
                return View(vm);
            }

            // تعيين التاريخ إذا لم يتم تعيينه
            if (vm.Date == default)
                vm.Date = DateOnly.FromDateTime(DateTime.Today);

            var dto = _mapper.Map<AdverseReactionDto>(vm);
            await _service.CreateAsync(dto);
            TempData["Success"] = "Reaction reported successfully.";
            return RedirectToAction(nameof(ByChild), new { childId = vm.ChildID });
        }

        // DELETE
        // غير Delete من HttpGet لـ HttpPost وخليه هو اللي يحذف مباشرة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int childId)
        {
            var reaction = await _service.GetByIdAsync(id);
            if (reaction == null) return NotFound();

            await _service.DeleteAsync(id);
            TempData["Success"] = "Reaction deleted successfully.";

            return RedirectToAction(nameof(ByChild), new { childId });
        }

        private async Task LoadViewBags()
        {
            var vaccines = await _vaccineService.GetAllAsync();
            ViewBag.Vaccines = new SelectList(vaccines, "VaccineID", "Name");
        }
    }
}