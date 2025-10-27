using AutoMapper;
using BudgetTracker.Models.DatabaseModels.MainDb.Income;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Incomes
{
    public class IncomeMapperProfile : Profile
    {
        public IncomeMapperProfile()
        {
            CreateMap<IncomeModel, GetIncomeDto>();
            CreateMap<IncomeModel[], GetIncomeDto[]>();
            CreateMap<PostIncomeDto, IncomeModel>();
            CreateMap<PutIncomeDto, IncomeModel>();
            CreateMap<PutIncomeDto, PutIncomeDto>();
            CreateMap<PostIncomeDto, PostIncomeDto>();

            //CreateMap<PostIncomeDto, string?>()
            //    .ConstructUsing(src => src.AssignmentComment);
            //CreateMap<PostIncomeDto, Guid>()
            //    .ConstructUsing(src => src.IdIncomeCategory);

            //CreateMap<PutIncomeDto, string?>()
            //    .ConstructUsing(src => src.AssignmentComment);
            //CreateMap<PutIncomeDto, Guid>()
            //    .ConstructUsing(src => src.IdIncomeCategory);
        }
    }
}
