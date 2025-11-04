using AutoMapper;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Payments
{
    public class ReguralPaymentProfile : Profile
    {
        public ReguralPaymentProfile()
        {
            CreateMap<RegularPaymentModel, GetReguralPaymentDto>();
            CreateMap<RegularPaymentModel[], GetReguralPaymentDto[]>();

            CreateMap<Guid, RegularPaymentModel>()
                .ForMember(dest => dest.OwnerId, act => act.MapFrom(src => src));

            CreateMap<PostReguralPaymentDto, RegularPaymentModel>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<PutReguralPaymentDto, RegularPaymentModel>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<PutReguralPaymentDto, PutReguralPaymentDto>();
            CreateMap<PostReguralPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
            CreateMap<PostReguralPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment ?? string.Empty);
        }
    }
}
