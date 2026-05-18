//using VaccinationTracker.DAL.Data;
//using VaccinationTracker.DAL.Repositories;
//using VaccinationTracker.DAL.Repositories.Interfaces;

//namespace VaccinationTracker.DAL.UnitOfWork
//{
//    public interface IUnitOfWork : IDisposable
//    {
//        IChildRepository Children { get; }
//        IVaccineRepository Vaccines { get; }
//        IVaccineSideEffectRepository VaccineSideEffects { get; }
//        IVaccinationScheduleRepository VaccinationSchedules { get; }
//        IHealthcareProviderRepository HealthcareProviders { get; }
//        IAppointmentRepository Appointments { get; }
//        IVaccinationRecordRepository VaccinationRecords { get; }
//        INotificationRepository Notifications { get; }
//        IAdverseReactionRepository AdverseReactions { get; }
//        IVaccineInventoryRepository VaccineInventories { get; }
//        IComplaintRepository Complaints { get; }
//        IAwarenessRepository AwarenessItems { get; }
//        Task<int> SaveChangesAsync();
//    }

//    public class UnitOfWork : IUnitOfWork
//    {
//        private readonly AppDbContext _ctx;

//        public IChildRepository Children { get; }
//        public IVaccineRepository Vaccines { get; }
//        public IVaccineSideEffectRepository VaccineSideEffects { get; }
//        public IVaccinationScheduleRepository VaccinationSchedules { get; }
//        public IHealthcareProviderRepository HealthcareProviders { get; }
//        public IAppointmentRepository Appointments { get; }
//        public IVaccinationRecordRepository VaccinationRecords { get; }
//        public INotificationRepository Notifications { get; }
//        public IAdverseReactionRepository AdverseReactions { get; }
//        public IVaccineInventoryRepository VaccineInventories { get; }
//        public IComplaintRepository Complaints { get; }
//        public IAwarenessRepository AwarenessItems { get; }

//        public UnitOfWork(AppDbContext ctx)
//        {
//            _ctx = ctx;
//            Children = new ChildRepository(ctx);
//            Vaccines = new VaccineRepository(ctx);
//            VaccineSideEffects = new VaccineSideEffectRepository(ctx);
//            VaccinationSchedules = new VaccinationScheduleRepository(ctx);
//            HealthcareProviders = new HealthcareProviderRepository(ctx);
//            Appointments = new AppointmentRepository(ctx);
//            VaccinationRecords = new VaccinationRecordRepository(ctx);
//            Notifications = new NotificationRepository(ctx);
//            AdverseReactions = new AdverseReactionRepository(ctx);
//            VaccineInventories = new VaccineInventoryRepository(ctx);
//            Complaints = new ComplaintRepository(ctx);
//            AwarenessItems = new AwarenessRepository(ctx);
//        }

//        public async Task<int> SaveChangesAsync() => await _ctx.SaveChangesAsync();
//        public void Dispose() => _ctx.Dispose();
//    }
//}