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

            CreateMap<PutIncomeCategoryDto, IncomeCategoryModel>();

            CreateMap<PostIncomeCategoryDto, IncomeCategoryModel>();
        }
    }
}
