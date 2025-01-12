using AutoMapper;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles
{
    public class PageMapperProfile : Profile
    {
        public PageMapperProfile()
        {
            CreateMap<int, ReturnPageDto>()
                .ForMember(dest => dest.Pages, opt => opt.MapFrom(src => src));
        }
    }
}
