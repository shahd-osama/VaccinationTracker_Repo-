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

        // ── GET: /Appointment/ByChild?childId=5 ──────────────
        // FIX: When childId is missing (0), auto-resolve the user's first child
        // instead of always redirecting to My Children.
        public async Task<IActionResult> ByChild(int childId = 0)
        {
            var userId = _userManager.GetUserId(User)!;
            var children = (await _childService.GetByParentAsync(userId)).ToList();

            // No children at all → prompt the user to add one
            if (!children.Any())
            {
                TempData["Error"] = "Please add a child profile first.";
                return RedirectToAction("Create", "Child");
            }

            // No childId supplied (nav-link click) → default to first child
            if (childId <= 0)
                childId = children.First().ChildID;

            // Supplied childId doesn't belong to this user → use first child
            if (!children.Any(c => c.ChildID == childId))
                childId = children.First().ChildID;

            var appointments = await _appointmentService.GetByChildAsync(childId);


            ViewBag.ChildID = childId;
            ViewBag.Children = new SelectList(children, "ChildID", "Name", childId);

            return View(_mapper.Map<IEnumerable<AppointmentViewModel>>(appointments));
        }

        // ── GET: /Appointment/Book?childId=5 ─────────────────
        public async Task<IActionResult> Book(int childId = 0)
        {
            // FIX: same resolution logic as ByChild
            var userId = _userManager.GetUserId(User)!;
            var children = (await _childService.GetByParentAsync(userId)).ToList();

            if (!children.Any())
            {
                TempData["Error"] = "Please add a child profile first.";
                return RedirectToAction("Create", "Child");
            }

            if (childId <= 0 || !children.Any(c => c.ChildID == childId))
                childId = children.First().ChildID;

            await LoadBookViewBags(childId);
            return View(new AppointmentViewModel
            {
                ChildID = childId,
                Date = DateOnly.FromDateTime(DateTime.Today.AddDays(1))
            });


        }

        // ── POST: /Appointment/Book ───────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(AppointmentViewModel vm)
        {
            if (vm.ProviderID <= 0)
                ModelState.AddModelError("ProviderID", "Please select a healthcare provider.");

            if (!ModelState.IsValid)
            {
                await LoadBookViewBags(vm.ChildID);
                return View(vm);
            }

            await _appointmentService.BookAsync(_mapper.Map<AppointmentDto>(vm));
            TempData["Success"] = "Appointment booked successfully.";
            return RedirectToAction(nameof(ByChild), new { childId = vm.ChildID });
        }
       

        // ── POST: /Appointment/Cancel ─────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, int childId)
        {
            await _appointmentService.CancelAppointmentAsync(id);
            TempData["Success"] = "Appointment cancelled.";
            return RedirectToAction(nameof(ByChild), new { childId });
        }

        // ── POST: /Appointment/Confirm ────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "HealthcareProvider,Admin")]
        public async Task<IActionResult> Confirm(int id, int childId)
        {
            await _appointmentService.ConfirmAppointmentAsync(id);
            TempData["Success"] = "Appointment confirmed.";
            return RedirectToAction(nameof(ByChild), new { childId });
        }

        // ── Private helpers ───────────────────────────────────
        private async Task LoadBookViewBags(int selectedChildId)
        {
            var userId = _userManager.GetUserId(User)!;
            var children = await _childService.GetByParentAsync(userId);
            var vaccines = await _vaccineService.GetAllAsync();
            var providers = await _providerService.GetAllAsync();

            ViewBag.Children = new SelectList(children, "ChildID", "Name", selectedChildId);
            ViewBag.Vaccines = new SelectList(vaccines, "VaccineID", "Name");
            ViewBag.Providers = new SelectList(providers, "ProviderID", "Name");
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
//        // FIX: Added IHealthcareProviderService to populate ProviderID dropdown
//        private readonly IHealthcareProviderService _providerService;
//        private readonly UserManager<ApplicationUser> _userManager;
//        private readonly IMapper _mapper;
//        private readonly INotificationService _notificationService;

//        public AppointmentController(
//            IAppointmentService appointmentService,
//            IChildService childService,
//            IVaccineService vaccineService,
//            IHealthcareProviderService providerService,   // FIX: injected
//            UserManager<ApplicationUser> userManager,
//            IMapper mapper, 
//            INotificationService notificationService)
//        {
//            _appointmentService = appointmentService;
//            _childService = childService;
//            _vaccineService = vaccineService;
//            _providerService = providerService;           // FIX: assigned
//            _userManager = userManager;
//            _mapper = mapper;
//            _notificationService = notificationService;
//        }

//        public async Task<IActionResult> ByChild(int childId)
//        {
//            // If childId is 0 (no child specified), redirect to children list
//            if (childId <= 0)
//            {
//                TempData["Error"] = "Please select a child first.";
//                return RedirectToAction("Index", "Child");
//            }

//            var appointments = await _appointmentService.GetByChildAsync(childId);
//            ViewBag.ChildID = childId;
//            return View(_mapper.Map<IEnumerable<AppointmentViewModel>>(appointments));
//        }

//        public async Task<IActionResult> Book(int childId)
//        {
//            if (childId <= 0)
//            {
//                TempData["Error"] = "Please select a child first.";
//                return RedirectToAction("Index", "Child");
//            }

//            // FIX: Load vaccines and providers for the dropdowns
//            var vaccines = await _vaccineService.GetAllAsync();
//            var providers = await _providerService.GetAllAsync();

//            ViewBag.Vaccines = new SelectList(vaccines, "VaccineID", "Name");
//            ViewBag.Providers = new SelectList(providers, "ProviderID", "Name");
//            ViewBag.ChildID = childId;

//            return View(new AppointmentViewModel
//            {
//                ChildID = childId,
//                Date = DateOnly.FromDateTime(DateTime.Today.AddDays(1))
//            });
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Book(AppointmentViewModel vm)
//        {
//            var user = await _userManager.GetUserAsync(User);
//            if (vm.ChildID <= 0)
//            {
//                ModelState.AddModelError("", "Invalid child selected.");
//                return await ReloadBookView(vm);
//            }

//            // FIX: Validate ProviderID
//            if (vm.ProviderID <= 0)
//            {
//                ModelState.AddModelError("ProviderID", "Please select a healthcare provider.");
//                return await ReloadBookView(vm);
//            }

//            if (!ModelState.IsValid)
//                return await ReloadBookView(vm);

//            await _appointmentService.BookAsync(_mapper.Map<AppointmentDto>(vm));

//            var notificationDto = new NotificationDto
//            {
//                UserID = user.Id  ,  
//                Message = $"Appointment booked for {vm.Vaccine.Name} on {vm.Date}.",
//                Date = DateOnly.FromDateTime(DateTime.Today),
//                Type = "Appointment"
//            };
//            await _notificationService.CreateAsync(notificationDto);

//            TempData["Success"] = "Appointment booked successfully.";
//            return RedirectToAction(nameof(ByChild), new { childId = vm.ChildID });
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Cancel(int id, int childId)
//        {
//            await _appointmentService.CancelAppointmentAsync(id);
//            TempData["Success"] = "Appointment cancelled.";
//            return RedirectToAction(nameof(ByChild), new { childId });
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        [Authorize(Roles = "HealthcareProvider,Admin")]
//        public async Task<IActionResult> Confirm(int id, int childId)
//        {
//            var appointmentDto = await _appointmentService.GetByIdAsync(id);
//            if (appointmentDto == null) return NotFound();

//            await _appointmentService.ConfirmAppointmentAsync(id);

//            var child = await _childService.GetByIdAsync(appointmentDto.ChildID);
//            if (child != null)
//            {
//                var notificationDto = new NotificationDto
//                {
//                    UserID = child.UserID,   // هذا هو parentUserId
//                    Message = $"Your appointment on {appointmentDto.Date} has been confirmed.",
//                    Date = DateOnly.FromDateTime(DateTime.Today),
//                    Type = "Confirmation"
//                };
//                await _notificationService.CreateAsync(notificationDto);
//            }

//            TempData["Success"] = "Appointment confirmed.";
//            return RedirectToAction(nameof(ByChild), new { childId });
//        }

//        // Helper: reload Book view with dropdowns
//        private async Task<IActionResult> ReloadBookView(AppointmentViewModel vm)
//        {
//            var vaccines = await _vaccineService.GetAllAsync();
//            var providers = await _providerService.GetAllAsync();
//            ViewBag.Vaccines = new SelectList(vaccines, "VaccineID", "Name");
//            ViewBag.Providers = new SelectList(providers, "ProviderID", "Name");
//            return View(vm);
//        }
//    }
//}