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
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Name, act => act.MapFrom(src => src.Name))
                .ForMember(dest => dest.IsPaid, act => act.MapFrom(src => src.IsPaid))
                .ForMember(dest => dest.Comment, act => act.MapFrom(src => src.Comment ?? string.Empty))
                .ForMember(dest => dest.Price, act => act.MapFrom(src => src.Price))
                .ForMember(dest => dest.Refund, act => act.MapFrom(src => src.Refund));

            CreateMap<PutReguralPaymentDto, RegularPaymentModel>();

            CreateMap<PostReguralPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PostReguralPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
            CreateMap<PutReguralPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PutReguralPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
        }
    }
}
