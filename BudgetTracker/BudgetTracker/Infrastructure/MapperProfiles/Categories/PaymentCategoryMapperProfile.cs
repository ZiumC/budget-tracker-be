using AutoMapper;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Categories
{
    public class PaymentCategoryMapperProfile : Profile
    {
        public PaymentCategoryMapperProfile()
        {
            CreateMap<PaymentCategory, GetPaymentCategoryDto>();
            CreateMap<PaymentCategory[], GetPaymentCategoryDto[]>();

            CreateMap<PostPaymentCategoryDto, PaymentCategory>();

            CreateMap<PutPaymentCategoryDto, PaymentCategory>();
        }
    }
}
