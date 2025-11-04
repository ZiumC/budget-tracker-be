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
                .ForMember(x => x.Id, opt => opt.Ignore());

            CreateMap<PutBudgetDto, DateTime?>()
                .ConvertUsing((src, dst, context) =>
                {
                    string? field = context.Items["Field"] as string;
                    return field switch
                    {
                        "dateStart" => src.DateStart,
                        "dateEnd" => src.DateEnd,
                        _ => null,
                    };
                });
        }
    }
}
