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
    public class VaccinationRecordController : Controller
    {
        private readonly IVaccinationRecordService _recordService;
        private readonly IChildService _childService;
        private readonly IVaccineService _vaccineService;
        private readonly IHealthcareProviderService _providerService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public VaccinationRecordController(
            IVaccinationRecordService recordService,
            IChildService childService,
            IVaccineService vaccineService,
            IHealthcareProviderService providerService,
            UserManager<ApplicationUser> userManager,
            IMapper mapper)
        {
            _recordService = recordService;
            _childService = childService;
            _vaccineService = vaccineService;
            _providerService = providerService;
            _userManager = userManager;
            _mapper = mapper;
        }

        // GET /VaccinationRecord/ByChild?childId=5
        public async Task<IActionResult> ByChild(int childId = 0)
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction(
                    "Index",
                    "VaccinationRecords",
                    new { area = "Admin" });
            var userId = _userManager.GetUserId(User)!;
            var children = (await _childService.GetByParentAsync(userId)).ToList();

            if (!children.Any())
            {
                TempData["Error"] = "Please add a child profile first.";
                return RedirectToAction("Create", "Child");
            }

            if (childId <= 0 || !children.Any(c => c.ChildID == childId))
                childId = children.First().ChildID;

            var selectedChild = children.First(c => c.ChildID == childId);
            var records = await _recordService.GetByChildAsync(childId);

            // FIX: consistent uppercase "D" — matches every ViewBag.ChildID read in the views
            ViewBag.ChildID = childId;
            ViewBag.ChildName = selectedChild.Name;
            ViewBag.Children = new SelectList(children, "ChildID", "Name", childId);

            return View(_mapper.Map<IEnumerable<VaccinationRecordViewModel>>(records));
        }

        // GET /VaccinationRecord/Create?childId=5
        public async Task<IActionResult> Create(int childId = 0)
        {
            var userId = _userManager.GetUserId(User)!;
            var children = (await _childService.GetByParentAsync(userId)).ToList();

            if (!children.Any())
            {
                TempData["Error"] = "Please add a child profile first.";
                return RedirectToAction("Create", "Child");
            }

            if (childId <= 0 || !children.Any(c => c.ChildID == childId))
                childId = children.First().ChildID;

            var selectedChild = children.First(c => c.ChildID == childId);

            // FIX: consistent uppercase "D"
            ViewBag.ChildID = childId;
            ViewBag.ChildName = selectedChild.Name;

            await LoadCreateViewBags(childId, children);
            return View(new VaccinationRecordViewModel
            {
                ChildID = childId,
                DateGiven = DateOnly.FromDateTime(DateTime.Today)
            });
        }

        // POST /VaccinationRecord/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VaccinationRecordViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadCreateViewBags(vm.ChildID);
                return View(vm);
            }

            await _recordService.CreateAsync(_mapper.Map<VaccinationRecordDto>(vm));
            TempData["SuccessMessage"] = "Vaccination record saved.";
            return RedirectToAction(nameof(ByChild), new { childId = vm.ChildID });
        }

        // POST /VaccinationRecord/Delete
        // FIX: This action was referenced in ByChild.cshtml but did not exist
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int childId)
        {
            await _recordService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Vaccination record deleted.";
            return RedirectToAction(nameof(ByChild), new { childId });
        }

        // POST /VaccinationRecord/MarkCompleted
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "HealthcareProvider,Admin")]
        public async Task<IActionResult> MarkCompleted(
            int id, int childId,
            DateTime administeredDate,
            string administeredBy,
            string? batchNumber)
        {
            await _recordService.MarkAsCompletedAsync(
                id, administeredDate, administeredBy, batchNumber);
            TempData["SuccessMessage"] = "Vaccination marked as completed.";
            return RedirectToAction(nameof(ByChild), new { childId });
        }

        // ── Helpers ───────────────────────────────────────────
        private async Task LoadCreateViewBags(int selectedChildId,
            IEnumerable<ChildDto>? children = null)
        {
            var userId = _userManager.GetUserId(User)!;
            children ??= await _childService.GetByParentAsync(userId);
            var vaccines = await _vaccineService.GetAllAsync();
            var providers = await _providerService.GetAllAsync();

            ViewBag.Children = new SelectList(children, "ChildID", "Name", selectedChildId);
            ViewBag.Vaccines = new SelectList(vaccines, "VaccineID", "Name");
            ViewBag.Providers = new SelectList(providers, "ProviderID", "Name");
        }
    }
}