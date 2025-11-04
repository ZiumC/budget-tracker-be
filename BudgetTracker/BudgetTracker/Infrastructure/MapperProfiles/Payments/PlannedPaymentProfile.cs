using AutoMapper;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Payments
{
    public class PlannedPaymentProfile : Profile
    {
        public PlannedPaymentProfile()
        {
            CreateMap<PlannedPaymentModel, GetPlannedPaymentDto>();
            CreateMap<PlannedPaymentModel[], GetPlannedPaymentDto[]>();

            CreateMap<Guid, PlannedPaymentModel>()
                .ForMember(dest => dest.OwnerId, act => act.MapFrom(src => src));

            CreateMap<PostPlannedPaymentDto, PlannedPaymentModel>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<PutPlannedPaymentDto, PlannedPaymentModel>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<PutPlannedPaymentDto, PutPlannedPaymentDto>();
            CreateMap<PostPlannedPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
            CreateMap<PostPlannedPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment ?? string.Empty);
        }
    }
}
