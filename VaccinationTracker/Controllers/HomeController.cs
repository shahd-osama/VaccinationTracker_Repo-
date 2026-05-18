using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.DAL.Models;
using VaccinationTracker.Models;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Controllers
{
    //[Authorize]
    public class HomeController : Controller
    {
        private readonly IVaccinationRecordService _recordService;
        private readonly IChildService _childService;
        private readonly IAppointmentService _appointmentService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public HomeController(
            IVaccinationRecordService recordService,
            IChildService childService,
            IAppointmentService appointmentService,
            UserManager<ApplicationUser> userManager,
            IMapper mapper)
        {
            _recordService = recordService;
            _childService = childService;
            _appointmentService = appointmentService;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            if (!User.Identity!.IsAuthenticated)
            {
                return RedirectToAction("Welcome");
            }

            var user = await _userManager.GetUserAsync(User);

            var children = await _childService.GetByParentAsync(user!.Id);
            var upcoming = await _recordService.GetUpcomingRemindersAsync(14);
            var overdue = await _recordService.GetOverdueRecordsAsync();
            var upcomingAppointments = await _appointmentService.GetUpcomingAsync(7);

            var vm = new DashboardViewModel
            {
                TotalChildren = children.Count(),
                UpcomingVaccinations = upcoming.Count(),
                OverdueVaccinations = overdue.Count(),
                Children = _mapper.Map<IEnumerable<ChildViewModel>>(children),
                RecentRecords = _mapper.Map<IEnumerable<VaccinationRecordViewModel>>(upcoming.Take(5)),
                UpcomingAppointments = _mapper.Map<IEnumerable<AppointmentViewModel>>(upcomingAppointments.Take(5))
            };

            return View("Dashboard", vm);
        }
        [AllowAnonymous]
        public IActionResult Welcome()
        {
            return View();
        }
    }
}
