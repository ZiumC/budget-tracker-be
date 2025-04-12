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

            CreateMap<Payment, GetReguralPaymentDto>();
            CreateMap<Payment[], GetReguralPaymentDto[]>();
            CreateMap<PostReguralPaymentDto, Payment>();
            CreateMap<PutReguralPaymentDto, Payment>();

            CreateMap<PaymentStatusDto, bool>();
        }
    }
}
