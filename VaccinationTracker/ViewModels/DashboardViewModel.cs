namespace VaccinationTracker.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalChildren { get; set; }
        public int UpcomingVaccinations { get; set; }
        public int OverdueVaccinations { get; set; }
       
        public IEnumerable<ChildViewModel> Children { get; set; } = [];
        public IEnumerable<VaccinationRecordViewModel> RecentRecords { get; set; } = [];
        public IEnumerable<AppointmentViewModel> UpcomingAppointments { get; set; } = [];
   }
}
