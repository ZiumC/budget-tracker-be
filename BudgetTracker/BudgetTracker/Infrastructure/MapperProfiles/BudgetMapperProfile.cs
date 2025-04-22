using AutoMapper;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles
{
    public class BudgetMapperProfile : Profile
    {
        public BudgetMapperProfile() 
        {
            CreateMap<BudgetModel, GetBudgetDto>();
            CreateMap<BudgetModel[], GetBudgetDto[]>();
            CreateMap<PutBudgetDto, BudgetModel>()
                .ForMember(x => x.Id, opt => opt.Ignore());
        }
    }
}
