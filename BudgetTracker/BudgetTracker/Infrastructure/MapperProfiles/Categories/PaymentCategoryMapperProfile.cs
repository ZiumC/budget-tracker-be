using AutoMapper;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Categories
{
    public class PaymentCategoryMapperProfile : Profile
    {
        public PaymentCategoryMapperProfile()
        {
            CreateMap<PaymentCategoryModel, GetPaymentCategoryDto>();
            CreateMap<PaymentCategoryModel[], GetPaymentCategoryDto[]>();

            CreateMap<PostPaymentCategoryDto, PaymentCategoryModel>();

            CreateMap<PutPaymentCategoryDto, PaymentCategoryModel>();
        }
    }
}
