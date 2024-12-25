using AutoMapper;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles
{
    public class IncomeMapperProfile : Profile
    {
        public IncomeMapperProfile()
        {
            CreateMap<Income, GetIncomeDto>();
            CreateMap<Income[], GetIncomeDto[]>();
            CreateMap<PostIncomeDto, Income>();
            CreateMap<PutIncomeDto, Income>();
        }
    }
}
