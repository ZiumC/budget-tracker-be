using AutoMapper;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles
{
    public class PaymentStatusMapperProfile : Profile
    {
        public PaymentStatusMapperProfile()
        {
            CreateMap<PaymentStatusDto, bool>();
        }
    }
}
