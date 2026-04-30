using System.Linq.Expressions;

namespace VaccinationTracker.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}

//using System.Linq.Expressions;
//using VaccinationTracker.DAL.Models;

//namespace VaccinationTracker.DAL.Repositories.Interfaces
//{
//    // ── Generic base ───────────────────────────────────────────
//    public interface IGenericRepository<T> where T : class
//    {
//        Task<IEnumerable<T>> GetAllAsync();
//        Task<T?> GetByIdAsync(int id);
//        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
//        Task AddAsync(T entity);
//        void Update(T entity);
//        void Delete(T entity);
//    }

//    // ── Child ──────────────────────────────────────────────────
//    public interface IChildRepository : IGenericRepository<Child>
//    {
//        Task<IEnumerable<Child>> GetByParentAsync(string userId);
//        Task<Child?> GetWithAllDetailsAsync(int childId);
//    }

//    // ── Vaccine ────────────────────────────────────────────────
//    public interface IVaccineRepository : IGenericRepository<Vaccine>
//    {
//        Task<Vaccine?> GetWithSchedulesAndEffectsAsync(int vaccineId);
//        Task<IEnumerable<Vaccine>> GetWithSchedulesAsync();
//    }

//    // ── VaccineSideEffect ──────────────────────────────────────
//    public interface IVaccineSideEffectRepository : IGenericRepository<VaccineSideEffect>
//    {
//        Task<IEnumerable<VaccineSideEffect>> GetCommonEffectsAsync();
//    }

//    // ── VaccinationSchedule ────────────────────────────────────
//    public interface IVaccinationScheduleRepository : IGenericRepository<VaccinationSchedule>
//    {
//        Task<IEnumerable<VaccinationSchedule>> GetByVaccineAsync(int vaccineId);
//    }

//    // ── HealthcareProvider ─────────────────────────────────────
//    public interface IHealthcareProviderRepository : IGenericRepository<HealthcareProvider>
//    {
//        Task<IEnumerable<HealthcareProvider>> GetByTypeAsync(string type);
//    }

//    // ── Appointment ────────────────────────────────────────────
//    public interface IAppointmentRepository : IGenericRepository<Appointment>
//    {
//        Task<IEnumerable<Appointment>> GetByChildAsync(int childId);
//        Task<IEnumerable<Appointment>> GetUpcomingAsync(int daysAhead = 7);
//        Task<IEnumerable<Appointment>> GetByProviderAsync(int providerId);
//    }

//    // ── VaccinationRecord ──────────────────────────────────────
//    public interface IVaccinationRecordRepository : IGenericRepository<VaccinationRecord>
//    {
//        Task<IEnumerable<VaccinationRecord>> GetByChildAsync(int childId);
//        Task<IEnumerable<VaccinationRecord>> GetByProviderAsync(int providerId);
//    }

//    // ── Notification ───────────────────────────────────────────
//    public interface INotificationRepository : IGenericRepository<Notification>
//    {
//        Task<IEnumerable<Notification>> GetByUserAsync(string userId);
//    }

//    // ── AdverseReaction ────────────────────────────────────────
//    public interface IAdverseReactionRepository : IGenericRepository<AdverseReaction>
//    {
//        Task<IEnumerable<AdverseReaction>> GetByChildAsync(int childId);
//    }

//    // ── VaccineInventory ───────────────────────────────────────
//    public interface IVaccineInventoryRepository : IGenericRepository<VaccineInventory>
//    {
//        Task<IEnumerable<VaccineInventory>> GetByProviderAsync(int providerId);
//        Task<IEnumerable<VaccineInventory>> GetLowStockAsync(int threshold = 10);
//    }

//    // ── Complaint ──────────────────────────────────────────────
//    public interface IComplaintRepository : IGenericRepository<Complaint>
//    {
//        Task<IEnumerable<Complaint>> GetByUserAsync(string userId);
//    }

//    // ── Awareness ──────────────────────────────────────────────
//    public interface IAwarenessRepository : IGenericRepository<Awareness>
//    {
//        Task<IEnumerable<Awareness>> GetPublishedAsync();
//        Task<IEnumerable<Awareness>> GetByCategoryAsync(string category);
//    }
//}