using AutoMapper;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles
{
    public class BudgetMapperProfile : Profile
    {
        public BudgetMapperProfile() 
        {
            CreateMap<Budget, GetBudgetDto>();
            CreateMap<Budget[], GetBudgetDto[]>();
        }
    }
}
