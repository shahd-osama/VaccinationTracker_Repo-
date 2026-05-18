using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VaccinationTracker.BLL.DTOs;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.DAL.Models;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IChildService _childService;
        private readonly IWebHostEnvironment _env;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IChildService childService,
            IWebHostEnvironment env)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _childService = childService;
            _env = env;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = new ApplicationUser
            {
                UserName = vm.Email,
                Email = vm.Email,
                Name = vm.Name,
                PhoneNumber = vm.Phone,
                NationalID = vm.NationalID,
                City = vm.City,
                Address = vm.Address,
                Age = vm.Age
            };

            var result = await _userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(vm);
            }

            await _userManager.AddToRoleAsync(user, "Parent");

            if (!string.IsNullOrWhiteSpace(vm.FirstChildName) && vm.FirstChildAge.HasValue)
            {
                await _childService.CreateAsync(new ChildDto
                {
                    UserID = user.Id,
                    Name = vm.FirstChildName.Trim(),
                    Age = vm.FirstChildAge.Value
                });
            }

            await _signInManager.SignInAsync(user, false);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(vm);

            var result = await _signInManager.PasswordSignInAsync(
                vm.Email, vm.Password, vm.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return Challenge();

            var children = await _childService.GetByParentAsync(user.Id);
            return View(MapProfile(user, children.Count()));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel vm, IFormFile? profilePhoto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return Challenge();

            if (!ModelState.IsValid)
            {
                vm.ChildrenCount = (await _childService.GetByParentAsync(user.Id)).Count();
                return View(vm);
            }

            user.Name = vm.Name;
            user.Email = vm.Email;
            user.UserName = vm.Email;
            user.PhoneNumber = vm.Phone;
            user.NationalID = vm.NationalID;
            user.DateOfBirth = vm.DateOfBirth;
            user.Gender = vm.Gender;
            user.City = vm.City;
            user.Address = vm.Address;
            user.Age = vm.Age;
            user.EmergencyContactName = vm.EmergencyContactName;
            user.EmergencyContactPhone = vm.EmergencyContactPhone;
            user.FamilyNotes = vm.FamilyNotes;
            user.NotifyByEmail = vm.NotifyByEmail;
            user.NotifyBySms = vm.NotifyBySms;
            user.NotifyAppointmentReminders = vm.NotifyAppointmentReminders;
            user.NotifyVaccinationUpdates = vm.NotifyVaccinationUpdates;
            user.ShareDataWithProviders = vm.ShareDataWithProviders;

            if (profilePhoto is { Length: > 0 })
            {
                var url = await SaveProfilePhotoAsync(profilePhoto, user.Id);
                if (url is not null)
                {
                    user.ProfileImageUrl = url;
                    vm.ProfileImageUrl = url;
                }
            }

            var update = await _userManager.UpdateAsync(user);
            if (!update.Succeeded)
            {
                foreach (var err in update.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);
                vm.ChildrenCount = (await _childService.GetByParentAsync(user.Id)).Count();
                return View(vm);
            }

            TempData["ProfileSaved"] = true;
            return RedirectToAction(nameof(Profile));
        }

        private static ProfileViewModel MapProfile(ApplicationUser user, int childrenCount) => new()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email ?? user.UserName ?? "",
            Phone = user.PhoneNumber,
            NationalID = user.NationalID,
            DateOfBirth = user.DateOfBirth,
            Gender = user.Gender,
            City = user.City,
            Address = user.Address,
            Age = user.Age,
            EmergencyContactName = user.EmergencyContactName,
            EmergencyContactPhone = user.EmergencyContactPhone,
            FamilyNotes = user.FamilyNotes,
            ProfileImageUrl = user.ProfileImageUrl,
            NotifyByEmail = user.NotifyByEmail,
            NotifyBySms = user.NotifyBySms,
            NotifyAppointmentReminders = user.NotifyAppointmentReminders,
            NotifyVaccinationUpdates = user.NotifyVaccinationUpdates,
            ShareDataWithProviders = user.ShareDataWithProviders,
            ChildrenCount = childrenCount
        };

        private async Task<string?> SaveProfilePhotoAsync(IFormFile file, string userId)
        {
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowed.Contains(ext)) return null;

            var dir = Path.Combine(_env.WebRootPath, "uploads", "profiles");
            Directory.CreateDirectory(dir);
            var fileName = $"{userId}{ext}";
            var path = Path.Combine(dir, fileName);
            await using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/uploads/profiles/{fileName}";
        }
    }
}
