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

            CreateMap<PutIncomeDto, IncomeCategoryAssignmentModel>()
                .ForMember(dest => dest.Id, act => act.Ignore())
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Comment, act => act.MapFrom(src => src.AssignmentComment))
                .ForMember(dest => dest.IdCategory, act => act.MapFrom(src => src.IdIncomeCategory));

            CreateMap<Guid, IncomeCategoryAssignmentModel>()
                .ForMember(dest => dest.IdIncome, act => act.MapFrom(src => src));
        }
    }
}
