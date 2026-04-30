using VaccinationTracker.BLL.DTOs;

namespace VaccinationTracker.BLL.Services.Interfaces
{
    public interface IChildService
    {
        Task<IEnumerable<ChildDto>> GetByParentAsync(string userId);
        Task<ChildDto?> GetByIdAsync(int id);
        Task<ChildDto> CreateAsync(ChildDto dto);
        Task UpdateAsync(ChildDto dto);
        Task DeleteAsync(int id);
    }

    public interface IVaccineService
    {
        Task<IEnumerable<VaccineDto>> GetAllAsync();
        Task<VaccineDto?> GetByIdAsync(int id);
        Task<VaccineDto?> GetWithDetailsAsync(int id);
        Task<VaccineDto> CreateAsync(VaccineDto dto);
        Task UpdateAsync(VaccineDto dto);
        Task DeleteAsync(int id);
    }

    public interface IVaccineSideEffectService
    {
        Task<IEnumerable<VaccineSideEffectDto>> GetAllAsync();
        Task<IEnumerable<VaccineSideEffectDto>> GetCommonAsync();
        Task<VaccineSideEffectDto> CreateAsync(VaccineSideEffectDto dto);
        Task DeleteAsync(int id);
    }

    public interface IVaccinationScheduleService
    {
        Task<IEnumerable<VaccinationScheduleDto>> GetByVaccineAsync(int vaccineId);
        Task<VaccinationScheduleDto> CreateAsync(VaccinationScheduleDto dto);
        Task DeleteAsync(int id);
    }

    public interface IHealthcareProviderService
    {
        Task<IEnumerable<HealthcareProviderDto>> GetAllAsync();
        Task<HealthcareProviderDto?> GetByIdAsync(int id);
        Task<HealthcareProviderDto> CreateAsync(HealthcareProviderDto dto);
        Task UpdateAsync(HealthcareProviderDto dto);
        Task DeleteAsync(int id);
    }

    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> GetByChildAsync(int childId);
        Task<IEnumerable<AppointmentDto>> GetUpcomingAsync(int daysAhead = 7);
        Task<IEnumerable<AppointmentDto>> GetByProviderAsync(int providerId);
        Task<AppointmentDto> BookAsync(AppointmentDto dto);
        Task CancelAppointmentAsync(int id);
        Task ConfirmAppointmentAsync(int id);
        Task UpdateStatusAsync(int appointmentId, string status);
        Task DeleteAsync(int id);
    }

    public interface IVaccinationRecordService
    {
        Task<IEnumerable<VaccinationRecordDto>> GetByChildAsync(int childId);
        Task<IEnumerable<VaccinationRecordDto>> GetByProviderAsync(int providerId);
        Task<VaccinationRecordDto> CreateAsync(VaccinationRecordDto dto);
        Task DeleteAsync(int id);

        Task MarkAsCompletedAsync(int id, DateTime date, string by, string? batch);

        Task<IEnumerable<VaccinationRecordDto>> GetUpcomingRemindersAsync(int days);
        Task<IEnumerable<VaccinationRecordDto>> GetOverdueRecordsAsync();
    }

    public interface INotificationService
    {
        Task<IEnumerable<NotificationDto>> GetByUserAsync(string userId);
        Task<NotificationDto> CreateAsync(NotificationDto dto);
        Task DeleteAsync(int id);
    }

    public interface IAdverseReactionService
    {
        Task<IEnumerable<AdverseReactionDto>> GetByChildAsync(int childId);
        Task<AdverseReactionDto> CreateAsync(AdverseReactionDto dto);
        Task UpdateStatusAsync(int reactionId, string status);
        Task DeleteAsync(int id);
    }

    public interface IVaccineInventoryService
    {
        Task<IEnumerable<VaccineInventoryDto>> GetByProviderAsync(int providerId);
        Task<IEnumerable<VaccineInventoryDto>> GetLowStockAsync(int threshold = 10);
        Task<VaccineInventoryDto> CreateAsync(VaccineInventoryDto dto);
        Task UpdateQuantityAsync(int inventoryId, int quantity);
 
    }

    public interface IComplaintService
    {
        Task<IEnumerable<ComplaintDto>> GetByUserAsync(string userId);
        Task<ComplaintDto> SubmitAsync(ComplaintDto dto);
        Task UpdateStatusAsync(int complaintId, string status);
    }

    public interface IAwarenessService
    {
        Task<IEnumerable<AwarenessDto>> GetPublishedAsync();
        Task<IEnumerable<AwarenessDto>> GetByCategoryAsync(string category);
        Task<AwarenessDto?> GetByIdAsync(int id);
        Task<AwarenessDto> CreateAsync(AwarenessDto dto);
        Task UpdateAsync(AwarenessDto dto);
        Task DeleteAsync(int id);
    }
}