using AutoMapper;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles
{
    public class IncomeMapperProfile : Profile
    {
        public IncomeMapperProfile()
        {
            CreateMap<Income, IncomeBaseDto>();
            CreateMap<Income[], IncomeBaseDto[]>();
        }
    }
}
