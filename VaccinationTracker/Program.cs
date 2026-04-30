using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VaccinationTracker.BLL.Mappings;
using VaccinationTracker.BLL.Services;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.DAL.Data;
using VaccinationTracker.DAL.Models;
using VaccinationTracker.DAL.UnitOfWork;
using VaccinationTracker.Mappings;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddAutoMapper(
    typeof(MappingProfile),
    typeof(ViewModelMappingProfile)
);


//var conn = builder.Configuration.GetConnectionString("DefaultConnection");
//Console.WriteLine($"CONN = {conn}");

// ── Database ──────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Identity (ONE registration only) ─────────────────────────
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireUppercase = false;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();


builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});


// ── AutoMapper ────────────────────────────────────────────────
//builder.Services.AddAutoMapper(typeof(MappingProfile));

// ── Unit of Work ──────────────────────────────────────────────
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ── BLL Services ──────────────────────────────────────────────
builder.Services.AddScoped<IChildService, ChildService>();
builder.Services.AddScoped<IVaccineService, VaccineService>();
builder.Services.AddScoped<IVaccineSideEffectService, VaccineSideEffectService>();
builder.Services.AddScoped<IVaccinationScheduleService, VaccinationScheduleService>();
builder.Services.AddScoped<IHealthcareProviderService, HealthcareProviderService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IVaccinationRecordService, VaccinationRecordService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IAdverseReactionService, AdverseReactionService>();
builder.Services.AddScoped<IVaccineInventoryService, VaccineInventoryService>();
builder.Services.AddScoped<IComplaintService, ComplaintService>();
builder.Services.AddScoped<IAwarenessService, AwarenessService>();

// ── MVC + Razor Pages ─────────────────────────────────────────
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// ── Seed roles ────────────────────────────────────────────────
//using (var scope = app.Services.CreateScope())
//{
//    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
//    foreach (var role in new[] { "Admin", "Parent" })
//        if (!await roleManager.RoleExistsAsync(role))
//            await roleManager.CreateAsync(new IdentityRole(role));
//}
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    foreach (var role in new[] { "Admin", "Parent", "HealthcareProvider" })
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }
}
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DataSeeder.SeedAsync(db);
}

app.Run();

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddControllersWithViews();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseRouting();

//app.UseAuthorization();

//app.MapStaticAssets();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}")
//    .WithStaticAssets();


//app.Run();
