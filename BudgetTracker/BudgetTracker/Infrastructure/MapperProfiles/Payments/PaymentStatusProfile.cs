using AutoMapper;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Payments
{
    public class PaymentStatusProfile : Profile
    {
        public PaymentStatusProfile()
        {
            CreateMap<PaymentStatusDto, bool>()
                .ConstructUsing(src => src.IsPaid);
            CreateMap<PaymentStatusDto, PaymentBase>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
