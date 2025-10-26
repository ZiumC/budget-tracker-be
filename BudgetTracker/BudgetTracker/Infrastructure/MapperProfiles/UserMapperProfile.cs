using AutoMapper;
using BudgetTracker.Models.Dtos.User;

namespace BudgetTracker.Infrastructure.MapperProfiles
{
    public class UserMapperProfile : Profile
    {
        public UserMapperProfile()
        {
            CreateMap<LoginDto, string>()
                .ConvertUsing(source => source.Password ?? string.Empty);
        }
    }
}
