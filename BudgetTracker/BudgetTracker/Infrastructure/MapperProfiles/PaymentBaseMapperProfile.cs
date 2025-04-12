using AutoMapper;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.Mappers
{
    public class PaymentBaseMapperProfile : Profile
    {
        public PaymentBaseMapperProfile()
        {
            CreateMap<PlannedPayment, GetPlannedPaymentDto>();
            CreateMap<PlannedPayment[], GetPlannedPaymentDto[]>();
            CreateMap<PostPlannedPaymentDto, PlannedPayment>();
            CreateMap<PutPlannedPaymentDto, PlannedPayment>();
            CreateMap<PostPlannedPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PostPlannedPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
            CreateMap<PutPlannedPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PutPlannedPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);


            CreateMap<Payment, GetReguralPaymentDto>();
            CreateMap<Payment[], GetReguralPaymentDto[]>();
            CreateMap<PostReguralPaymentDto, Payment>();
            CreateMap<PutReguralPaymentDto, Payment>();
            CreateMap<PostReguralPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PostReguralPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
            CreateMap<PutReguralPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PutReguralPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);


            CreateMap<PaymentStatusDto, bool>();
        }
    }
}
