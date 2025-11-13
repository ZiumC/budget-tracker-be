using AutoMapper;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.User;

namespace BudgetTracker.Infrastructure.MapperProfiles
{
    public class UserMapperProfile : Profile
    {
        public UserMapperProfile()
        {
            CreateMap<UserModel, GetUserDto>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
            //.ForMember(dest => dest.Id, act => act.MapFrom(src => src.Id))
            //.ForMember(dest => dest.Login, act => act.MapFrom(src => src.Login))
            //.ForMember(dest => dest.Email, act => act.MapFrom(src => src.Email))
            //.ForMember(dest => dest.IsEmailConfirmed, act => act.MapFrom(src => src.IsEmailConfirmed))
            //.ForMember(dest => dest.SuspendedDate, act => act.MapFrom(src => src.SuspendedDate));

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

            CreateMap<SetPasswordDto, string>()
                .ConvertUsing((src, dest, context) =>
                {
                    string? field = context.Items["Field"] as string;
                    return field switch
                    {
                        "login" => src.Login ?? string.Empty,
                        "email" => src.Email ?? string.Empty,
                        "pass" => src.NewPassword ?? string.Empty,
                        "challangePass" => src.ChallangePassword ?? string.Empty,
                        _ => string.Empty,
                    };
                });

            CreateMap<ResetPasswordDto, string>()
                .ConvertUsing((src, dest, context) =>
                {
                    string? field = context.Items["Field"] as string;
                    return field switch
                    {
                        "login" => src.Login ?? string.Empty,
                        "email" => src.Email ?? string.Empty,
                        _ => string.Empty,
                    };
                });

            CreateMap<LoginDto, string>()
                .ConstructUsing(dest => dest.Password);

            CreateMap<VerifyDto, string>()
                .ConstructUsing(dest => dest.Code);

            CreateMap<ChangeUserPasswordDto, string>()
                .ConvertUsing((src, dest, context) =>
                {
                    string? field = context.Items["Field"] as string;
                    return field switch
                    {
                        "pass" => src.Password ?? string.Empty,
                        "newPass" => src.NewPassword ?? string.Empty,
                        _ => string.Empty,
                    };
                });
        }
    }
}
