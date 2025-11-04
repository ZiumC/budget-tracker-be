using AutoMapper;
using BudgetTracker.Models.DatabaseModels.MainDb;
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
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
