using AutoMapper;
using BudgetTracker.Models.DatabaseModels.MainDb.Income;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Incomes
{
    public class IncomeMapperProfile : Profile
    {
        public IncomeMapperProfile()
        {
            CreateMap<IncomeModel, GetIncomeDto?>();
            CreateMap<IncomeModel[], GetIncomeDto[]>();

            CreateMap<Guid, IncomeModel>()
                .ForMember(dest => dest.OwnerId, act => act.MapFrom(src => src));

            CreateMap<PostIncomeDto, IncomeModel>()
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Name, act => act.MapFrom(src => src.Name))
                .ForMember(dest => dest.Wage, act => act.MapFrom(src => src.Wage))
                .ForMember(dest => dest.Savings, act => act.MapFrom(src => src.Savings))
                .ForMember(dest => dest.IsSurplus, act => act.MapFrom(src => src.IsSurplus))
                .ForMember(dest => dest.ForSavings, act => act.MapFrom(src => src.ForSavings));

            CreateMap<PutIncomeDto, IncomeModel>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(dest => dest.DateUpdated, act => act.MapFrom(src => DateTime.Now))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<PutIncomeDto, PutIncomeDto>();
            CreateMap<PostIncomeDto, PostIncomeDto>();

        }
    }
}
