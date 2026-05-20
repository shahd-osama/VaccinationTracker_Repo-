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

namespace VaccinationTracker.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ComplaintsController : Controller
    {
       
        private readonly IComplaintService _service;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;
        public ComplaintsController(
          AppDbContext context,
          IMapper mapper,
          IComplaintService service,
          UserManager<ApplicationUser> userManager)
            {
                _context = context;
                _service = service;
                _mapper = mapper;
                _userManager = userManager;
            }
        [HttpGet]
        public async Task<IActionResult> Index(string? status, string? search)
        {
            var query = _context.Complaints.Include(c => c.User).AsQueryable();
            if (!string.IsNullOrEmpty(status))
                query = query.Where(c => c.Status == status);
            if (!string.IsNullOrEmpty(search))
                query = query.Where(c => c.Description.Contains(search) || (c.User != null && c.User.Email.Contains(search)));

            var complaints = await query.OrderByDescending(c => c.Date).ToListAsync();
            var viewModels = complaints.Select(c => new ComplaintViewModel
            {
                ComplaintID = c.ComplaintID,
                Description = c.Description,
                Status = c.Status,
                Date = c.Date,
                UserName = c.User.UserName
            }).ToList();

            ViewBag.StatusFilter = status;
            ViewBag.Search = search;
            return View(viewModels);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status , string description)
        {
            var complaint = await _context.Complaints.FindAsync(id);
            if (complaint == null) return NotFound();
            complaint.Status = status;
            complaint.Description = description; 
            await _context.SaveChangesAsync();
            TempData["AdminSuccess"] = "Status updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var complaint = await _context.Complaints.FindAsync(id);
            if (complaint != null)
            {
                _context.Complaints.Remove(complaint);
                await _context.SaveChangesAsync();
                TempData["AdminSuccess"] = "Complaint deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
        // GET: Edit complaint
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var complaint = await _context.Complaints
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.ComplaintID == id);
            if (complaint == null) return NotFound();

            var model = new ComplaintViewModel
            {
                ComplaintID = complaint.ComplaintID,
                //Description = complaint.Description,
                Status = complaint.Status,
                Date = complaint.Date,
                UserName = complaint.User?.UserName ?? "Unknown User"
            };
            return View(model);
        }

        // POST: Edit complaint
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ComplaintViewModel model)
        {
            if (id != model.ComplaintID) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var complaint = await _context.Complaints.FindAsync(id);
            if (complaint == null) return NotFound();

            //complaint.Description = model.Description;
            complaint.Status = model.Status;
            // لا نغير UserID أو Date

            await _context.SaveChangesAsync();
            TempData["AdminSuccess"] = "Complaint updated successfully.";
            return RedirectToAction(nameof(Index));
        }

      
    }
}