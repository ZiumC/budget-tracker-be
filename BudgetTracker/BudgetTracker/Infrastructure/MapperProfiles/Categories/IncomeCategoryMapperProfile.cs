using AutoMapper;
using BudgetTracker.Models.DatabaseModels.MainDb.Income;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Categories
{
    public class IncomeCategoryMapperProfile : Profile
    {
        public IncomeCategoryMapperProfile()
        {
            CreateMap<IncomeCategoryModel, GetIncomeCategoryDto>();
            CreateMap<IncomeCategoryModel[], GetIncomeCategoryDto[]>();

            CreateMap<Guid, IncomeCategoryModel>()
               .ForMember(dest => dest.OwnerId, act => act.MapFrom(src => src));

            CreateMap<PutIncomeCategoryDto, IncomeCategoryModel>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<PostIncomeCategoryDto, IncomeCategoryModel>()
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Name, act => act.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, act => act.MapFrom(src => src.Description));
        }
    }
}
