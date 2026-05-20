using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VaccinationTracker.BLL.DTOs;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.DAL.Data;
using VaccinationTracker.DAL.Models;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Controllers
{
    [Authorize]
    public class ComplaintController : Controller
    {
        private readonly IComplaintService _service;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly AppDbContext _context;

        public ComplaintController(
            IComplaintService service,
            IMapper mapper,
            UserManager<ApplicationUser> userManager,
            AppDbContext context)         
        {
            _service = service;
            _mapper = mapper;
            _userManager = userManager;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("Index", "Complaints", new { area = "Admin" });

            var user = await _userManager.GetUserAsync(User);

            var data = await _service.GetByUserAsync(user!.Id);

            return View(_mapper.Map<IEnumerable<ComplaintViewModel>>(data));
        }

        public IActionResult Submit(){
            return View(new ComplaintViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(ComplaintViewModel vm)
        {

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                return View(vm);
            }

            var user = await _userManager.GetUserAsync(User);

            var dto = _mapper.Map<ComplaintDto>(vm);

            dto.UserID = user!.Id;
            dto.UserName = user.UserName;
            dto.Date = DateTime.Now;
            dto.Status = "Open";

            await _service.SubmitAsync(dto);

            TempData["SuccessMessage"] = "Complaint submitted successfully.";

            return RedirectToAction(nameof(Index));

         
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Submit(ComplaintViewModel vm)
        //{
        //    if (!ModelState.IsValid)
        //        return View(vm);

        //    var user = await _userManager.GetUserAsync(User);

        //    var dto = _mapper.Map<ComplaintDto>(vm);

        //    dto.UserID = user!.Id;
        //    dto.Date = DateTime.Now;
        //    dto.Status = "Open";

        //    await _service.SubmitAsync(dto);

        //    TempData["SuccessMessage"] = "Complaint submitted successfully.";

        //    return RedirectToAction(nameof(Index));
        //}

    }
}
