using AutoMapper;
using BudgetTracker.Models.DatabaseModels.MainDb.Income;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Incomes
{
    public class IncomeAssignmentProfile : Profile
    {
        public IncomeAssignmentProfile()
        {
            CreateMap<IncomeCategoryAssignmentModel, GetIncomeAssignmentDto>();
        }
    }
}
