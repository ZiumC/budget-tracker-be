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
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Name, act => act.MapFrom(src => src.Name))
                .ForMember(dest => dest.IsPaid, act => act.MapFrom(src => src.IsPaid))
                .ForMember(dest => dest.Comment, act => act.MapFrom(src => src.Comment ?? string.Empty))
                .ForMember(dest => dest.Estimated, act => act.MapFrom(src => src.Estimated))
                .ForMember(dest => dest.RealPrice, act => act.MapFrom(src => src.RealPrice));

            CreateMap<PutPlannedPaymentDto, PlannedPaymentModel>();

            CreateMap<PostPlannedPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PostPlannedPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
            CreateMap<PutPlannedPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PutPlannedPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
        }
    }
}
