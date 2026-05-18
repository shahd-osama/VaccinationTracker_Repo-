using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.DAL.Models;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Controllers
{
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly INotificationService _service;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public NotificationController(INotificationService service, UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _service = service;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var data = await _service.GetByUserAsync(user!.Id);

            if (data == null || !data.Any())
            {
                var dummyNotifications = new List<NotificationViewModel>
        {
            new NotificationViewModel { Message = "Welcome to TEFLY! 🎉", Date = DateOnly.FromDateTime(DateTime.Today), Type = "Info" },
            new NotificationViewModel { Message = "Your child's vaccination is due soon.", Date = DateOnly.FromDateTime(DateTime.Today.AddDays(-1)), Type = "Reminder" },
            new NotificationViewModel { Message = "Appointment confirmed with Dr. Ahmed.", Date = DateOnly.FromDateTime(DateTime.Today.AddDays(-2)), Type = "Appointment" }
        };
                return View(dummyNotifications);
            }

            return View(_mapper.Map<IEnumerable<NotificationViewModel>>(data));
        }
    }
}
