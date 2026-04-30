
using VaccinationTracker.DAL.Models;

namespace VaccinationTracker.DAL.Repositories.Interfaces
{
    public interface IChildRepository : IGenericRepository<Child>
    {
        Task<IEnumerable<Child>> GetByParentAsync(string userId);
        Task<Child?> GetWithAllDetailsAsync(int childId);
    }

    public interface IVaccineRepository : IGenericRepository<Vaccine>
    {
        Task<Vaccine?> GetWithSchedulesAndEffectsAsync(int vaccineId);
        Task<IEnumerable<Vaccine>> GetWithSchedulesAsync();
    }

    public interface IVaccineSideEffectRepository : IGenericRepository<VaccineSideEffect>
    {
        Task<IEnumerable<VaccineSideEffect>> GetCommonEffectsAsync();
    }

    public interface IVaccinationScheduleRepository : IGenericRepository<VaccinationSchedule>
    {
        Task<IEnumerable<VaccinationSchedule>> GetByVaccineAsync(int vaccineId);
    }

    public interface IHealthcareProviderRepository : IGenericRepository<HealthcareProvider>
    {
        Task<IEnumerable<HealthcareProvider>> GetByTypeAsync(string type);
    }

    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        Task<IEnumerable<Appointment>> GetByChildAsync(int childId);
        Task<IEnumerable<Appointment>> GetUpcomingAsync(int daysAhead = 7);
        Task<IEnumerable<Appointment>> GetByProviderAsync(int providerId);
    }

    public interface IVaccinationRecordRepository : IGenericRepository<VaccinationRecord>
    {
        Task<IEnumerable<VaccinationRecord>> GetByChildAsync(int childId);
        Task<IEnumerable<VaccinationRecord>> GetByProviderAsync(int providerId);
    }

    public interface INotificationRepository : IGenericRepository<Notification>
    {
        Task<IEnumerable<Notification>> GetByUserAsync(string userId);
    }

    public interface IAdverseReactionRepository : IGenericRepository<AdverseReaction>
    {
        Task<IEnumerable<AdverseReaction>> GetByChildAsync(int childId);
    }

    public interface IVaccineInventoryRepository : IGenericRepository<VaccineInventory>
    {
        Task<IEnumerable<VaccineInventory>> GetByProviderAsync(int providerId);
        Task<IEnumerable<VaccineInventory>> GetLowStockAsync(int threshold = 10);
    }

    public interface IComplaintRepository : IGenericRepository<Complaint>
    {
        Task<IEnumerable<Complaint>> GetByUserAsync(string userId);
    }

    public interface IAwarenessRepository : IGenericRepository<Awareness>
    {
        Task<IEnumerable<Awareness>> GetPublishedAsync();
        Task<IEnumerable<Awareness>> GetByCategoryAsync(string category);
    }
}
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace VaccinationTracker.DAL.Repositories.Interfaces
//{
//    internal class ISpecificRepositories
//    {
//    }
//}