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

            CreateMap<Guid, PaymentCategoryModel>()
                .ForMember(dest => dest.OwnerId, act => act.MapFrom(src => src));

            CreateMap<PostPaymentCategoryDto, PaymentCategoryModel>()
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Name, act => act.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, act => act.MapFrom(src => src.Description))
                .ForMember(dest => dest.IsNeeds, act => act.MapFrom(src => src.IsNeeds))
                .ForMember(dest => dest.IsWants, act => act.MapFrom(src => src.IsWants))
                .ForMember(dest => dest.IsSavings, act => act.MapFrom(src => src.IsSavings));

            CreateMap<PutPaymentCategoryDto, PaymentCategoryModel>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
