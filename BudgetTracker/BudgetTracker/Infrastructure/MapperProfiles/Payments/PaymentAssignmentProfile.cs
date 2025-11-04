using AutoMapper;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Payments
{
    public class PaymentAssignmentProfile : Profile
    {
        public PaymentAssignmentProfile()
        {
            CreateMap<PaymentCategoryAssignmentModel, GetPaymentAssignmentDto>();

            CreateMap<PutReguralPaymentDto, PaymentCategoryAssignmentModel>()
                .ForMember(dest => dest.Id, act => act.Ignore())
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Comment, act => act.MapFrom(src => src.AssignmentComment))
                .ForMember(dest => dest.IdCategory, act => act.MapFrom(src => src.IdPaymentCategory));

            CreateMap<PutPlannedPaymentDto, PaymentCategoryAssignmentModel>()
                .ForMember(dest => dest.Id, act => act.Ignore())
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Comment, act => act.MapFrom(src => src.AssignmentComment))
                .ForMember(dest => dest.IdCategory, act => act.MapFrom(src => src.IdPaymentCategory));

            CreateMap<Guid, PaymentCategoryAssignmentModel>()
                   .ForMember(dest => dest.IdPayment, act => act.MapFrom(src => src));
        }
    }
}
