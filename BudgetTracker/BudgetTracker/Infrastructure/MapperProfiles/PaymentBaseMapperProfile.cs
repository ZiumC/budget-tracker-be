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

            CreateMap<Payment, GetPaymentDto>();
            CreateMap<Payment[], GetPaymentDto[]>();
            CreateMap<PostPaymentDto, Payment>();
            CreateMap<PutPaymentDto, Payment>();

            CreateMap<PaymentStatusDto, bool>();
        }
    }
}
