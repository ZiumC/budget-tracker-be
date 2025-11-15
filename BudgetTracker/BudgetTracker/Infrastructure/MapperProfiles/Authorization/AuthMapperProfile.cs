using AutoMapper;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.User;

namespace BudgetTracker.Infrastructure.MapperProfiles.Authorization
{
    public class AuthMapperProfile : Profile
    {
        public AuthMapperProfile()
        {
            CreateMap<NewPasswordDto, string>()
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

            CreateMap<ChangeUserEmailDto, string>()
                .ConvertUsing((src, dest, context) =>
                {
                    string? field = context.Items["Field"] as string;
                    return field switch
                    {
                        "pass" => src.Password ?? string.Empty,
                        "email" => src.Email ?? string.Empty,
                        _ => string.Empty,
                    };
                });

            CreateMap<ChallangeEmailDto, string>()
                .ConvertUsing((src, dest, context) =>
                {
                    string? field = context.Items["Field"] as string;
                    return field switch
                    {
                        "email" => src.Email ?? string.Empty,
                        "code" => src.Code ?? string.Empty,
                        _ => string.Empty,
                    };
                });

        }
    }
}
