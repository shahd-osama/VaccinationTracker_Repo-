using AutoMapper;
using VaccinationTracker.BLL.DTOs;
using VaccinationTracker.BLL.Services.Interfaces;
using VaccinationTracker.DAL.Models;
using VaccinationTracker.DAL.UnitOfWork;

namespace VaccinationTracker.BLL.Services
{
    // ── Child ──────────────────────────────────────────────────
    public class ChildService : IChildService
    {
        private readonly IUnitOfWork _uow; private readonly IMapper _map;
        public ChildService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }

        public async Task<IEnumerable<ChildDto>> GetByParentAsync(string userId)
            => _map.Map<IEnumerable<ChildDto>>(await _uow.Children.GetByParentAsync(userId));

        public async Task<ChildDto?> GetByIdAsync(int id)
        {
            var c = await _uow.Children.GetByIdAsync(id); return c is null ? null : _map.Map<ChildDto>(c);
        }

        public async Task<ChildDto> CreateAsync(ChildDto dto)
        {
            var e = _map.Map<Child>(dto); await _uow.Children.AddAsync(e);
            await _uow.SaveChangesAsync(); return _map.Map<ChildDto>(e);
        }

        public async Task UpdateAsync(ChildDto dto) { _uow.Children.Update(_map.Map<Child>(dto)); await _uow.SaveChangesAsync(); }

        public async Task DeleteAsync(int id)
        {
            var e = await _uow.Children.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Child {id} not found.");
            _uow.Children.Delete(e); await _uow.SaveChangesAsync();
        }
    }

    // ── Vaccine ────────────────────────────────────────────────
    public class VaccineService : IVaccineService
    {
        private readonly IUnitOfWork _uow; private readonly IMapper _map;
        public VaccineService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }

        public async Task<IEnumerable<VaccineDto>> GetAllAsync()
            => _map.Map<IEnumerable<VaccineDto>>(await _uow.Vaccines.GetAllAsync());

        public async Task<VaccineDto?> GetByIdAsync(int id)
        { var v = await _uow.Vaccines.GetByIdAsync(id); return v is null ? null : _map.Map<VaccineDto>(v); }

        public async Task<VaccineDto?> GetWithDetailsAsync(int id)
        { var v = await _uow.Vaccines.GetWithSchedulesAndEffectsAsync(id); return v is null ? null : _map.Map<VaccineDto>(v); }

        public async Task<VaccineDto> CreateAsync(VaccineDto dto)
        { var e = _map.Map<Vaccine>(dto); await _uow.Vaccines.AddAsync(e); await _uow.SaveChangesAsync(); return _map.Map<VaccineDto>(e); }

        public async Task UpdateAsync(VaccineDto dto) { _uow.Vaccines.Update(_map.Map<Vaccine>(dto)); await _uow.SaveChangesAsync(); }

        public async Task DeleteAsync(int id)
        { var e = await _uow.Vaccines.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Vaccine {id} not found."); _uow.Vaccines.Delete(e); await _uow.SaveChangesAsync(); }
    }

    // ── VaccineSideEffect ──────────────────────────────────────
    public class VaccineSideEffectService : IVaccineSideEffectService
    {
        private readonly IUnitOfWork _uow; private readonly IMapper _map;
        public VaccineSideEffectService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }

        public async Task<IEnumerable<VaccineSideEffectDto>> GetAllAsync()
            => _map.Map<IEnumerable<VaccineSideEffectDto>>(await _uow.VaccineSideEffects.GetAllAsync());

        public async Task<IEnumerable<VaccineSideEffectDto>> GetCommonAsync()
            => _map.Map<IEnumerable<VaccineSideEffectDto>>(await _uow.VaccineSideEffects.GetCommonEffectsAsync());

        public async Task<VaccineSideEffectDto> CreateAsync(VaccineSideEffectDto dto)
        { var e = _map.Map<VaccineSideEffect>(dto); await _uow.VaccineSideEffects.AddAsync(e); await _uow.SaveChangesAsync(); return _map.Map<VaccineSideEffectDto>(e); }

        public async Task DeleteAsync(int id)
        { var e = await _uow.VaccineSideEffects.GetByIdAsync(id) ?? throw new KeyNotFoundException(); _uow.VaccineSideEffects.Delete(e); await _uow.SaveChangesAsync(); }
    }

    // ── VaccinationSchedule ────────────────────────────────────
    public class VaccinationScheduleService : IVaccinationScheduleService
    {
        private readonly IUnitOfWork _uow; private readonly IMapper _map;
        public VaccinationScheduleService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }

        public async Task<IEnumerable<VaccinationScheduleDto>> GetByVaccineAsync(int vaccineId)
            => _map.Map<IEnumerable<VaccinationScheduleDto>>(await _uow.VaccinationSchedules.GetByVaccineAsync(vaccineId));

        public async Task<VaccinationScheduleDto> CreateAsync(VaccinationScheduleDto dto)
        { var e = _map.Map<VaccinationSchedule>(dto); await _uow.VaccinationSchedules.AddAsync(e); await _uow.SaveChangesAsync(); return _map.Map<VaccinationScheduleDto>(e); }

        public async Task DeleteAsync(int id)
        { var e = await _uow.VaccinationSchedules.GetByIdAsync(id) ?? throw new KeyNotFoundException(); _uow.VaccinationSchedules.Delete(e); await _uow.SaveChangesAsync(); }
    }

    // ── HealthcareProvider ─────────────────────────────────────
    public class HealthcareProviderService : IHealthcareProviderService
    {
        private readonly IUnitOfWork _uow; private readonly IMapper _map;
        public HealthcareProviderService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }

        public async Task<IEnumerable<HealthcareProviderDto>> GetAllAsync()
            => _map.Map<IEnumerable<HealthcareProviderDto>>(await _uow.HealthcareProviders.GetAllAsync());

        public async Task<HealthcareProviderDto?> GetByIdAsync(int id)
        { var p = await _uow.HealthcareProviders.GetByIdAsync(id); return p is null ? null : _map.Map<HealthcareProviderDto>(p); }

        public async Task<HealthcareProviderDto> CreateAsync(HealthcareProviderDto dto)
        { var e = _map.Map<HealthcareProvider>(dto); await _uow.HealthcareProviders.AddAsync(e); await _uow.SaveChangesAsync(); return _map.Map<HealthcareProviderDto>(e); }

        public async Task UpdateAsync(HealthcareProviderDto dto) { _uow.HealthcareProviders.Update(_map.Map<HealthcareProvider>(dto)); await _uow.SaveChangesAsync(); }

        public async Task DeleteAsync(int id)
        { var e = await _uow.HealthcareProviders.GetByIdAsync(id) ?? throw new KeyNotFoundException(); _uow.HealthcareProviders.Delete(e); await _uow.SaveChangesAsync(); }
    }

    // ── Appointment ────────────────────────────────────────────
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _uow; private readonly IMapper _map;
        public AppointmentService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }

        public async Task<IEnumerable<AppointmentDto>> GetByChildAsync(int childId)
            => _map.Map<IEnumerable<AppointmentDto>>(await _uow.Appointments.GetByChildAsync(childId));

        public async Task<IEnumerable<AppointmentDto>> GetUpcomingAsync(int daysAhead = 7)
            => _map.Map<IEnumerable<AppointmentDto>>(await _uow.Appointments.GetUpcomingAsync(daysAhead));

        public async Task<IEnumerable<AppointmentDto>> GetByProviderAsync(int providerId)
            => _map.Map<IEnumerable<AppointmentDto>>(await _uow.Appointments.GetByProviderAsync(providerId));

        public async Task<AppointmentDto> BookAsync(AppointmentDto dto)
        { var e = _map.Map<Appointment>(dto); e.Status = "Pending"; await _uow.Appointments.AddAsync(e); await _uow.SaveChangesAsync(); return _map.Map<AppointmentDto>(e); }

        public async Task UpdateStatusAsync(int id, string status)
        { var e = await _uow.Appointments.GetByIdAsync(id) ?? throw new KeyNotFoundException(); e.Status = status; _uow.Appointments.Update(e); await _uow.SaveChangesAsync(); }

        public async Task DeleteAsync(int id)
        { var e = await _uow.Appointments.GetByIdAsync(id) ?? throw new KeyNotFoundException(); _uow.Appointments.Delete(e); await _uow.SaveChangesAsync(); }

        public async Task CancelAppointmentAsync(int id)
        {
            var e = await _uow.Appointments.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException();

            e.Status = "Cancelled";
            _uow.Appointments.Update(e);
            await _uow.SaveChangesAsync();
        }

        public async Task ConfirmAppointmentAsync(int id)
        {
            var e = await _uow.Appointments.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException();

            e.Status = "Confirmed";
            _uow.Appointments.Update(e);
            await _uow.SaveChangesAsync();
        }
    }

    // ── VaccinationRecord ──────────────────────────────────────
    public class VaccinationRecordService : IVaccinationRecordService
    {
        private readonly IUnitOfWork _uow; private readonly IMapper _map;
        public VaccinationRecordService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }

        public async Task<IEnumerable<VaccinationRecordDto>> GetByChildAsync(int childId)
            => _map.Map<IEnumerable<VaccinationRecordDto>>(await _uow.VaccinationRecords.GetByChildAsync(childId));

        public async Task<IEnumerable<VaccinationRecordDto>> GetByProviderAsync(int providerId)
            => _map.Map<IEnumerable<VaccinationRecordDto>>(await _uow.VaccinationRecords.GetByProviderAsync(providerId));

        public async Task<VaccinationRecordDto> CreateAsync(VaccinationRecordDto dto)
        { var e = _map.Map<VaccinationRecord>(dto); await _uow.VaccinationRecords.AddAsync(e); await _uow.SaveChangesAsync(); return _map.Map<VaccinationRecordDto>(e); }

        public async Task DeleteAsync(int id)
        { var e = await _uow.VaccinationRecords.GetByIdAsync(id) ?? throw new KeyNotFoundException(); _uow.VaccinationRecords.Delete(e); await _uow.SaveChangesAsync(); }

        public async Task MarkAsCompletedAsync(int id, DateTime date, string by, string? batch)
        {
            var e = await _uow.VaccinationRecords.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException();

            e.DateGiven = DateOnly.FromDateTime(date);
            e.GivenBy = by;
            e.BatchNumber = batch;
            e.Status = "Completed";

            _uow.VaccinationRecords.Update(e);
            await _uow.SaveChangesAsync();
        }

        public async Task<IEnumerable<VaccinationRecordDto>> GetUpcomingRemindersAsync(int days)
        {
            var data = await _uow.VaccinationRecords.GetAllAsync();
            return _map.Map<IEnumerable<VaccinationRecordDto>>(data);
        }

        public async Task<IEnumerable<VaccinationRecordDto>> GetOverdueRecordsAsync()
        {
            var data = await _uow.VaccinationRecords.GetAllAsync();
            return _map.Map<IEnumerable<VaccinationRecordDto>>(data);
        }
    }

    // ── Notification ───────────────────────────────────────────
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _uow; private readonly IMapper _map;
        public NotificationService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }

        public async Task<IEnumerable<NotificationDto>> GetByUserAsync(string userId)
            => _map.Map<IEnumerable<NotificationDto>>(await _uow.Notifications.GetByUserAsync(userId));

        public async Task<NotificationDto> CreateAsync(NotificationDto dto)
        { var e = _map.Map<Notification>(dto); await _uow.Notifications.AddAsync(e); await _uow.SaveChangesAsync(); return _map.Map<NotificationDto>(e); }

        public async Task DeleteAsync(int id)
        { var e = await _uow.Notifications.GetByIdAsync(id) ?? throw new KeyNotFoundException(); _uow.Notifications.Delete(e); await _uow.SaveChangesAsync(); }
    }

    // ── AdverseReaction ────────────────────────────────────────
    public class AdverseReactionService : IAdverseReactionService
    {
        private readonly IUnitOfWork _uow; private readonly IMapper _map;
        public AdverseReactionService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }

        public async Task<IEnumerable<AdverseReactionDto>> GetByChildAsync(int childId)
            => _map.Map<IEnumerable<AdverseReactionDto>>(await _uow.AdverseReactions.GetByChildAsync(childId));

        public async Task<AdverseReactionDto> CreateAsync(AdverseReactionDto dto)
        { var e = _map.Map<AdverseReaction>(dto); await _uow.AdverseReactions.AddAsync(e); await _uow.SaveChangesAsync(); return _map.Map<AdverseReactionDto>(e); }

        public async Task UpdateStatusAsync(int id, string status)
        { var e = await _uow.AdverseReactions.GetByIdAsync(id) ?? throw new KeyNotFoundException(); e.Status = status; _uow.AdverseReactions.Update(e); await _uow.SaveChangesAsync(); }
       
        public async Task DeleteAsync(int id)
        {
            var e = await _uow.AdverseReactions.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException();

            _uow.AdverseReactions.Delete(e);
            await _uow.SaveChangesAsync();
        }
    }

    // ── VaccineInventory ───────────────────────────────────────
    public class VaccineInventoryService : IVaccineInventoryService
    {
        private readonly IUnitOfWork _uow; private readonly IMapper _map;
        public VaccineInventoryService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }

        public async Task<IEnumerable<VaccineInventoryDto>> GetByProviderAsync(int providerId)
            => _map.Map<IEnumerable<VaccineInventoryDto>>(await _uow.VaccineInventories.GetByProviderAsync(providerId));

        public async Task<IEnumerable<VaccineInventoryDto>> GetLowStockAsync(int threshold = 10)
            => _map.Map<IEnumerable<VaccineInventoryDto>>(await _uow.VaccineInventories.GetLowStockAsync(threshold));

        public async Task<VaccineInventoryDto> CreateAsync(VaccineInventoryDto dto)
        { var e = _map.Map<VaccineInventory>(dto); await _uow.VaccineInventories.AddAsync(e); await _uow.SaveChangesAsync(); return _map.Map<VaccineInventoryDto>(e); }

        public async Task UpdateQuantityAsync(int id, int quantity)
        { var e = await _uow.VaccineInventories.GetByIdAsync(id) ?? throw new KeyNotFoundException(); e.Quantity = quantity; _uow.VaccineInventories.Update(e); await _uow.SaveChangesAsync(); }
    }

    // ── Complaint ──────────────────────────────────────────────
    public class ComplaintService : IComplaintService
    {
        private readonly IUnitOfWork _uow; private readonly IMapper _map;
        public ComplaintService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }

        public async Task<IEnumerable<ComplaintDto>> GetByUserAsync(string userId)
            => _map.Map<IEnumerable<ComplaintDto>>(await _uow.Complaints.GetByUserAsync(userId));

        public async Task<ComplaintDto> SubmitAsync(ComplaintDto dto)
        { var e = _map.Map<Complaint>(dto); e.Date = DateOnly.FromDateTime(DateTime.Today); await _uow.Complaints.AddAsync(e); await _uow.SaveChangesAsync(); return _map.Map<ComplaintDto>(e); }

        public async Task UpdateStatusAsync(int id, string status)
        { var e = await _uow.Complaints.GetByIdAsync(id) ?? throw new KeyNotFoundException(); e.Status = status; _uow.Complaints.Update(e); await _uow.SaveChangesAsync(); }
    }

    // ── Awareness ──────────────────────────────────────────────
    public class AwarenessService : IAwarenessService
    {
        private readonly IUnitOfWork _uow; private readonly IMapper _map;
        public AwarenessService(IUnitOfWork uow, IMapper map) { _uow = uow; _map = map; }

        public async Task<IEnumerable<AwarenessDto>> GetPublishedAsync()
            => _map.Map<IEnumerable<AwarenessDto>>(await _uow.AwarenessItems.GetPublishedAsync());

        public async Task<IEnumerable<AwarenessDto>> GetByCategoryAsync(string category)
            => _map.Map<IEnumerable<AwarenessDto>>(await _uow.AwarenessItems.GetByCategoryAsync(category));

        public async Task<AwarenessDto?> GetByIdAsync(int id)
        { var a = await _uow.AwarenessItems.GetByIdAsync(id); return a is null ? null : _map.Map<AwarenessDto>(a); }

        public async Task<AwarenessDto> CreateAsync(AwarenessDto dto)
        { var e = _map.Map<Awareness>(dto); await _uow.AwarenessItems.AddAsync(e); await _uow.SaveChangesAsync(); return _map.Map<AwarenessDto>(e); }

        public async Task UpdateAsync(AwarenessDto dto) { _uow.AwarenessItems.Update(_map.Map<Awareness>(dto)); await _uow.SaveChangesAsync(); }

        public async Task DeleteAsync(int id)
        { var e = await _uow.AwarenessItems.GetByIdAsync(id) ?? throw new KeyNotFoundException(); _uow.AwarenessItems.Delete(e); await _uow.SaveChangesAsync(); }
    }
}