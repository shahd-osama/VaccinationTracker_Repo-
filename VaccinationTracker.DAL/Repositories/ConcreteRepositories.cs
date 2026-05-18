//using Microsoft.EntityFrameworkCore;
//using System.Collections.Generic;
//using System.Linq.Expressions;
//using VaccinationTracker.DAL.Data;
//using VaccinationTracker.DAL.Models;
//using VaccinationTracker.DAL.Repositories.Interfaces;

//namespace VaccinationTracker.DAL.Repositories
//{


//    // ── Child ──────────────────────────────────────────────────
//    public class ChildRepository : GenericRepository<Child>, IChildRepository
//    {
//        public ChildRepository(AppDbContext ctx) : base(ctx) { }

//        public async Task<IEnumerable<Child>> GetByParentAsync(string userId)
//            => await _set.Where(c => c.UserID == userId)
//                         .Include(c => c.VaccinationRecords).ThenInclude(r => r.Vaccine)
//                         .ToListAsync();

//        public async Task<Child?> GetWithAllDetailsAsync(int childId)
//            => await _set
//                .Include(c => c.VaccinationRecords).ThenInclude(r => r.Vaccine)
//                .Include(c => c.VaccinationRecords).ThenInclude(r => r.Provider)
//                .Include(c => c.Appointments).ThenInclude(a => a.Vaccine)
//                .Include(c => c.Appointments).ThenInclude(a => a.Provider)
//                .Include(c => c.AdverseReactions).ThenInclude(ar => ar.Vaccine)
//                .FirstOrDefaultAsync(c => c.ChildID == childId);
//    }

//    // ── Vaccine ────────────────────────────────────────────────
//    public class VaccineRepository : GenericRepository<Vaccine>, IVaccineRepository
//    {
//        public VaccineRepository(AppDbContext ctx) : base(ctx) { }

//        public async Task<Vaccine?> GetWithSchedulesAndEffectsAsync(int vaccineId)
//            => await _set
//                .Include(v => v.VaccinationSchedules)
//                .Include(v => v.VaccineEffects).ThenInclude(ve => ve.SideEffect)
//                .FirstOrDefaultAsync(v => v.VaccineID == vaccineId);

//        public async Task<IEnumerable<Vaccine>> GetWithSchedulesAsync()
//            => await _set.Include(v => v.VaccinationSchedules).ToListAsync();

//    }

//    // ── VaccineSideEffect ──────────────────────────────────────
//    public class VaccineSideEffectRepository : GenericRepository<VaccineSideEffect>, IVaccineSideEffectRepository
//    {
//        public VaccineSideEffectRepository(AppDbContext ctx) : base(ctx) { }

//        public async Task<IEnumerable<VaccineSideEffect>> GetCommonEffectsAsync()
//            => await _set.Where(e => e.IsCommon).ToListAsync();
//    }

//    // ── VaccinationSchedule ────────────────────────────────────
//    public class VaccinationScheduleRepository : GenericRepository<VaccinationSchedule>, IVaccinationScheduleRepository
//    {
//        public VaccinationScheduleRepository(AppDbContext ctx) : base(ctx) { }

//        public async Task<IEnumerable<VaccinationSchedule>> GetByVaccineAsync(int vaccineId)
//            => await _set.Where(s => s.VaccineID == vaccineId).OrderBy(s => s.DoseNumber).ToListAsync();
//    }

//    // ── HealthcareProvider ─────────────────────────────────────
//    public class HealthcareProviderRepository : GenericRepository<HealthcareProvider>, IHealthcareProviderRepository
//    {
//        public HealthcareProviderRepository(AppDbContext ctx) : base(ctx) { }

//        public async Task<IEnumerable<HealthcareProvider>> GetByTypeAsync(string type)
//            => await _set.Where(p => p.Type == type).ToListAsync();
//    }

//    // ── Appointment ────────────────────────────────────────────
//    public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
//    {
//        public AppointmentRepository(AppDbContext ctx) : base(ctx) { }

//        public async Task<IEnumerable<Appointment>> GetByChildAsync(int childId)
//            => await _set
//                .Where(a => a.ChildID == childId)
//                .Include(a => a.Vaccine)
//                .Include(a => a.Provider)
//                .OrderBy(a => a.Date)
//                .ToListAsync();

//        public async Task<IEnumerable<Appointment>> GetUpcomingAsync(int daysAhead = 7)
//        {
//            var today = DateOnly.FromDateTime(DateTime.Today);
//            var cutoff = DateOnly.FromDateTime(DateTime.Today.AddDays(daysAhead));
//            return await _set
//                .Where(a => a.Status == "Pending" && a.Date >= today && a.Date <= cutoff)
//                .Include(a => a.Child)
//                .Include(a => a.Vaccine)
//                .Include(a => a.Provider)
//                .OrderBy(a => a.Date)
//                .ToListAsync();
//        }

//        public async Task<IEnumerable<Appointment>> GetByProviderAsync(int providerId)
//            => await _set
//                .Where(a => a.ProviderID == providerId)
//                .Include(a => a.Child)
//                .Include(a => a.Vaccine)
//                .OrderBy(a => a.Date)
//                .ToListAsync();
//    }

//    // ── VaccinationRecord ──────────────────────────────────────
//    public class VaccinationRecordRepository : GenericRepository<VaccinationRecord>, IVaccinationRecordRepository
//    {
//        public VaccinationRecordRepository(AppDbContext ctx) : base(ctx) { }

//        public async Task<IEnumerable<VaccinationRecord>> GetByChildAsync(int childId)
//            => await _set
//                .Where(r => r.ChildID == childId)
//                .Include(r => r.Vaccine)
//                .Include(r => r.Provider)
//                .OrderByDescending(r => r.DateGiven)
//                .ToListAsync();

//        public async Task<IEnumerable<VaccinationRecord>> GetByProviderAsync(int providerId)
//            => await _set
//                .Where(r => r.ProviderID == providerId)
//                .Include(r => r.Child)
//                .Include(r => r.Vaccine)
//                .OrderByDescending(r => r.DateGiven)
//                .ToListAsync();
//    }

//    // ── Notification ───────────────────────────────────────────
//    public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
//    {
//        public NotificationRepository(AppDbContext ctx) : base(ctx) { }

//        public async Task<IEnumerable<Notification>> GetByUserAsync(string userId)
//            => await _set.Where(n => n.UserID == userId)
//                         .OrderByDescending(n => n.Date)
//                         .ToListAsync();
//    }

//    // ── AdverseReaction ────────────────────────────────────────
//    public class AdverseReactionRepository : GenericRepository<AdverseReaction>, IAdverseReactionRepository
//    {
//        public AdverseReactionRepository(AppDbContext ctx) : base(ctx) { }

//        public async Task<IEnumerable<AdverseReaction>> GetByChildAsync(int childId)
//            => await _set.Where(ar => ar.ChildID == childId)
//                         .Include(ar => ar.Vaccine)
//                         .OrderByDescending(ar => ar.Date)
//                         .ToListAsync();
//    }

//    // ── VaccineInventory ───────────────────────────────────────
//    public class VaccineInventoryRepository : GenericRepository<VaccineInventory>, IVaccineInventoryRepository
//    {
//        public VaccineInventoryRepository(AppDbContext ctx) : base(ctx) { }

//        public async Task<IEnumerable<VaccineInventory>> GetByProviderAsync(int providerId)
//            => await _set.Where(i => i.ProviderID == providerId)
//                         .Include(i => i.Vaccine)
//                         .ToListAsync();

//        public async Task<IEnumerable<VaccineInventory>> GetLowStockAsync(int threshold = 10)
//            => await _set.Where(i => i.Quantity <= threshold)
//                         .Include(i => i.Vaccine)
//                         .Include(i => i.Provider)
//                         .ToListAsync();
//    }

//    // ── Complaint ──────────────────────────────────────────────
//    public class ComplaintRepository : GenericRepository<Complaint>, IComplaintRepository
//    {
//        public ComplaintRepository(AppDbContext ctx) : base(ctx) { }

//        public async Task<IEnumerable<Complaint>> GetByUserAsync(string userId)
//            => await _set.Where(c => c.UserID == userId)
//                         .OrderByDescending(c => c.Date)
//                         .ToListAsync();
//    }

//    // ── Awareness ──────────────────────────────────────────────
//    public class AwarenessRepository : GenericRepository<Awareness>, IAwarenessRepository
//    {
//        public AwarenessRepository(AppDbContext ctx) : base(ctx) { }

//        public async Task<IEnumerable<Awareness>> GetPublishedAsync()
//            => await _set.Where(a => a.Status == "Published").ToListAsync();

//        public async Task<IEnumerable<Awareness>> GetByCategoryAsync(string category)
//            => await _set.Where(a => a.Category == category && a.Status == "Published").ToListAsync();
//    }
//}
//// ── Generic ────────────────────────────────────────────────
////    public class GenericRepository<T> : IGenericRepository<T> where T : class
////    {
////        protected readonly AppDbContext _ctx;
////        protected readonly DbSet<T> _set;
////        public GenericRepository(AppDbContext ctx) { _ctx = ctx; _set = ctx.Set<T>(); }

////        public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();
////        public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
////        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> p) => await _set.Where(p).ToListAsync();
////        public async Task AddAsync(T e) => await _set.AddAsync(e);
////        public void Update(T e) => _set.Update(e);
////        public void Delete(T e) => _set.Remove(e);
////    }