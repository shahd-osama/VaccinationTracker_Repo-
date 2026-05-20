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
    public class AppointmentController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IChildService _childService;
        private readonly IVaccineService _vaccineService;
        private readonly IHealthcareProviderService _providerService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public AppointmentController(
            IAppointmentService appointmentService,
            IChildService childService,
            IVaccineService vaccineService,
            IHealthcareProviderService providerService,
            UserManager<ApplicationUser> userManager,
            IMapper mapper)
        {
            _appointmentService = appointmentService;
            _childService = childService;
            _vaccineService = vaccineService;
            _providerService = providerService;
            _userManager = userManager;
            _mapper = mapper;
        }

        // ===========================
        // Appointments By Child
        // ===========================
        public async Task<IActionResult> ByChild(int childId = 0)
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction(
                    "Index",
                    "Appointments",
                    new { area = "Admin" });

            var userId = _userManager.GetUserId(User)!;

            var children = (await _childService
                .GetByParentAsync(userId))
                .ToList();

            if (!children.Any())
            {
                TempData["ErrorMessage"] =
                    "Please add a child first.";

                return RedirectToAction("Create", "Child");
            }

            if (childId <= 0)
                childId = children.First().ChildID;

            if (!children.Any(c => c.ChildID == childId))
                childId = children.First().ChildID;

            var selectedChild = children
                .FirstOrDefault(c => c.ChildID == childId);

            var appointments = (await _appointmentService
                .GetByChildAsync(childId))
                .ToList();

            var vm = _mapper
                .Map<List<AppointmentViewModel>>(appointments);

            foreach (var item in vm)
            {
                item.ChildName = selectedChild?.Name;
            }

            ViewBag.ChildID = childId;
            ViewBag.ChildName = selectedChild?.Name;

            ViewBag.Children = new SelectList(
                children,
                "ChildID",
                "Name",
                childId);

            return View(vm);
        }

        // ===========================
        // GET Book
        // ===========================
        public async Task<IActionResult> Book(int childId = 0)
        {
            var userId = _userManager.GetUserId(User)!;

            var children = (await _childService
                .GetByParentAsync(userId))
                .ToList();

            if (!children.Any())
            {
                TempData["ErrorMessage"] =
                    "Please add a child first.";

                return RedirectToAction("Create", "Child");
            }

            if (childId <= 0)
                childId = children.First().ChildID;

            if (!children.Any(c => c.ChildID == childId))
                childId = children.First().ChildID;

            var selectedChild = children
                .FirstOrDefault(c => c.ChildID == childId);

            await LoadBookViewBags(childId);

            return View(new AppointmentViewModel
            {
                ChildID = childId,
                ChildName = selectedChild?.Name,
                Date = DateOnly.FromDateTime(
                    DateTime.Today.AddDays(1))
            });
        }

        // ===========================
        // POST Book
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(
            AppointmentViewModel vm)
        {
            if (vm.ProviderID <= 0)
            {
                ModelState.AddModelError(
                    "ProviderID",
                    "Please select a provider.");
            }

            if (vm.VaccineID <= 0)
            {
                ModelState.AddModelError(
                    "VaccineID",
                    "Please select a vaccine.");
            }

            if (!ModelState.IsValid)
            {
                await LoadBookViewBags(vm.ChildID);
                return View(vm);
            }

            await _appointmentService.BookAsync(
                _mapper.Map<AppointmentDto>(vm));

            TempData["Success"] =
                "Appointment booked successfully.";

            return RedirectToAction(
                nameof(ByChild),
                new { childId = vm.ChildID });
        }

        // ===========================
        // Cancel
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(
            int id,
            int childId)
        {
            await _appointmentService
                .CancelAppointmentAsync(id);

            TempData["Success"] =
                "Appointment cancelled.";

            return RedirectToAction(
                nameof(ByChild),
                new { childId });
        }

        // ===========================
        // Confirm
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "HealthcareProvider,Admin")]
        public async Task<IActionResult> Confirm(
            int id,
            int childId)
        {
            await _appointmentService
                .ConfirmAppointmentAsync(id);

            TempData["Success"] =
                "Appointment confirmed.";

            return RedirectToAction(
                nameof(ByChild),
                new { childId });
        }

        // ===========================
        // Helpers
        // ===========================
        private async Task LoadBookViewBags(
            int selectedChildId)
        {
            var userId = _userManager.GetUserId(User)!;

            var children = await _childService
                .GetByParentAsync(userId);

            var vaccines =
                await _vaccineService.GetAllAsync();

            var providers =
                await _providerService.GetAllAsync();

            ViewBag.Children = new SelectList(
                children,
                "ChildID",
                "Name",
                selectedChildId);

            ViewBag.Vaccines = new SelectList(
                vaccines,
                "VaccineID",
                "Name");

            ViewBag.Providers = new SelectList(
                providers,
                "ProviderID",
                "Name");
        }
    }
}

//using AutoMapper;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using VaccinationTracker.BLL.DTOs;
//using VaccinationTracker.BLL.Services.Interfaces;
//using VaccinationTracker.DAL.Models;
//using VaccinationTracker.ViewModels;

//namespace VaccinationTracker.Controllers
//{
//    [Authorize]
//    public class AppointmentController : Controller
//    {
//        private readonly IAppointmentService _appointmentService;
//        private readonly IChildService _childService;
//        private readonly IVaccineService _vaccineService;
//        private readonly IHealthcareProviderService _providerService;
//        private readonly UserManager<ApplicationUser> _userManager;
//        private readonly IMapper _mapper;

//        public AppointmentController(
//            IAppointmentService appointmentService,
//            IChildService childService,
//            IVaccineService vaccineService,
//            IHealthcareProviderService providerService,
//            UserManager<ApplicationUser> userManager,
//            IMapper mapper)
//        {
//            _appointmentService = appointmentService;
//            _childService = childService;
//            _vaccineService = vaccineService;
//            _providerService = providerService;
//            _userManager = userManager;
//            _mapper = mapper;
//        }

//        // ── GET: /Appointment/ByChild?childId=5 ──────────────
//        // FIX: When childId is missing (0), auto-resolve the user's first child
//        // instead of always redirecting to My Children.
//        public async Task<IActionResult> ByChild(int childId = 0)
//        {
//            var userId = _userManager.GetUserId(User)!;
//            var children = (await _childService.GetByParentAsync(userId)).ToList();

//            // No children at all → prompt the user to add one
//            if (!children.Any())
//            {
//                TempData["Error"] = "Please add a child profile first.";
//                return RedirectToAction("Create", "Child");
//            }

//            // No childId supplied (nav-link click) → default to first child
//            if (childId <= 0)
//                childId = children.First().ChildID;

//            // Supplied childId doesn't belong to this user → use first child
//            if (!children.Any(c => c.ChildID == childId))
//                childId = children.First().ChildID;

//            var appointments = (await _appointmentService.GetByChildAsync(childId)).ToList();

//            var selectedChild = children.FirstOrDefault(c => c.ChildID == childId);

//            var vm = _mapper.Map<List<AppointmentViewModel>>(appointments);

//            foreach (var item in vm)
//            {
//                item.ChildName = selectedChild?.Name;
//            }


//            ViewBag.ChildID = childId;
//            ViewBag.Children = new SelectList(children, "ChildID", "Name", childId);

//            //return View(_mapper.Map<IEnumerable<AppointmentViewModel>>(appointments));
//            return View(vm);
//        }

//        // ── GET: /Appointment/Book?childId=5 ─────────────────
//        public async Task<IActionResult> Book(int childId = 0)
//        {
//            // FIX: same resolution logic as ByChild
//            var userId = _userManager.GetUserId(User)!;
//            var children = (await _childService.GetByParentAsync(userId)).ToList();

//            if (!children.Any())
//            {
//                TempData["Error"] = "Please add a child profile first.";
//                return RedirectToAction("Create", "Child");
//            }

//            if (childId <= 0 || !children.Any(c => c.ChildID == childId))
//                childId = children.First().ChildID;

//            await LoadBookViewBags(childId);
//            return View(new AppointmentViewModel
//            {
//                ChildID = childId,
//                Date = DateOnly.FromDateTime(DateTime.Today.AddDays(1))
//            });


//        }

//        // ── POST: /Appointment/Book ───────────────────────────
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Book(AppointmentViewModel vm)
//        {
//            if (vm.ProviderID <= 0)
//                ModelState.AddModelError("ProviderID", "Please select a healthcare provider.");

//            if (!ModelState.IsValid)
//            {
//                await LoadBookViewBags(vm.ChildID);
//                return View(vm);
//            }

//            await _appointmentService.BookAsync(_mapper.Map<AppointmentDto>(vm));
//            TempData["Success"] = "Appointment booked successfully.";
//            return RedirectToAction(nameof(ByChild), new { childId = vm.ChildID });
//        }


//        // ── POST: /Appointment/Cancel ─────────────────────────
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Cancel(int id, int childId)
//        {
//            await _appointmentService.CancelAppointmentAsync(id);
//            TempData["Success"] = "Appointment cancelled.";
//            return RedirectToAction(nameof(ByChild), new { childId });
//        }

//        // ── POST: /Appointment/Confirm ────────────────────────
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        [Authorize(Roles = "HealthcareProvider,Admin")]
//        public async Task<IActionResult> Confirm(int id, int childId)
//        {
//            await _appointmentService.ConfirmAppointmentAsync(id);
//            TempData["Success"] = "Appointment confirmed.";
//            return RedirectToAction(nameof(ByChild), new { childId });
//        }

//        // ── Private helpers ───────────────────────────────────
//        private async Task LoadBookViewBags(int selectedChildId)
//        {
//            var userId = _userManager.GetUserId(User)!;
//            var children = await _childService.GetByParentAsync(userId);
//            var vaccines = await _vaccineService.GetAllAsync();
//            var providers = await _providerService.GetAllAsync();

//            ViewBag.Children = new SelectList(children, "ChildID", "Name", selectedChildId);
//            ViewBag.Vaccines = new SelectList(vaccines, "VaccineID", "Name");
//            ViewBag.Providers = new SelectList(providers, "ProviderID", "Name");
//        }
//    }
//}