using AutoMapper;
using VaccinationTracker.BLL.DTOs;
using VaccinationTracker.ViewModels;

namespace VaccinationTracker.Mappings
{
    public class ViewModelMappingProfile : Profile
    {
        public ViewModelMappingProfile()
        {
            CreateMap<ChildDto, ChildViewModel>().ReverseMap();
            CreateMap<VaccineDto, VaccineViewModel>().ReverseMap();
            CreateMap<AppointmentDto, AppointmentViewModel>().ReverseMap();
            CreateMap<VaccinationRecordDto, VaccinationRecordViewModel>().ReverseMap();
            CreateMap<HealthcareProviderDto, HealthcareProviderViewModel>().ReverseMap();
            CreateMap<AdverseReactionDto, AdverseReactionViewModel>().ReverseMap();
            CreateMap<AwarenessDto, AwarenessViewModel>().ReverseMap();
            CreateMap<ComplaintDto, ComplaintViewModel>().ReverseMap();
            CreateMap<NotificationDto, NotificationViewModel>().ReverseMap();
            CreateMap<VaccineSideEffectDto, VaccineSideEffectViewModel>().ReverseMap();

        }
    }
}
