using AutoMapper;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Models.Dtos.User;

namespace BudgetTracker.Infrastructure.MapperProfiles
{
    public class UserMapperProfile : Profile
    {
        public UserMapperProfile()
        {
            CreateMap<UserModel, GetUserDto>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<UserModel, GetUserDto>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<RegisterUserDto, UserModel>()
                .ForMember(dest => dest.Email, act => act.MapFrom(src => src.Email))
                .ForMember(dest => dest.Login, act => act.MapFrom(src => src.Login))
                .ForMember(dest => dest.LoginAttempts, act => act.MapFrom(src => 0))
                .ForMember(dest => dest.IsEmailConfirmed, act => act.MapFrom(src => false));

            CreateMap<UserModel, ChallangeEmailModel>()
                .ForMember(dest => dest.Email, act => act.MapFrom(src => src.Email))
                .ForMember(dest => dest.Login, act => act.MapFrom(src => src.Login));

            CreateMap<UserModel, ChallangePasswordModel>()
                .ForMember(dest => dest.Email, act => act.MapFrom(src => src.Email))
                .ForMember(dest => dest.Login, act => act.MapFrom(src => src.Login));
        }
    }
}
