using AutoMapper;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.Mappers
{
    public class PaymentMapperProfile : Profile
    {
        public PaymentMapperProfile()
        {
            CreateMap<Payment, GetPaymentDto>();
            CreateMap<Payment[], GetPaymentDto[]>();
            CreateMap<PostPaymentDto, Payment>();
            CreateMap<PutPaymentDto, Payment>();
            CreateMap<PatchPaymentDto, bool>();
        }
    }
}
