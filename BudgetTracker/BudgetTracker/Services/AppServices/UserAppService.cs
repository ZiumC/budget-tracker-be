using AutoMapper;
using BudgetTracker.Infrastructure.Security;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;
using BudgetTracker.Services.AuthServices.Interfaces;
using System.Security.Claims;

namespace BudgetTracker.Services.AppServices
{
    public class UserAppService : IUserAppService
    {
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IUserRepository _userRepository;
        private readonly ITokenAuthService _tokenAuthService;
        private readonly string _passwordPepper;
        private readonly int _suspencionInMinutes;

        public UserAppService(
            ILogger<UserAppService> logger,
            IMapper mapper,
            IConfiguration config,
            ITokenAuthService tokenAuthService,
            IUserRepository userRepository)
        {
            _logger = logger;
            _mapper = mapper;
            _config = config;
            _tokenAuthService = tokenAuthService;
            _userRepository = userRepository;
            _passwordPepper = config["Application:PasswordPepper"]!;
            _suspencionInMinutes = config.GetValue<int>("Application:SuspencionInMinutes");
        }

        public async Task<ServiceStatus<JwtDto>> AuthenticateUserAsync(LoginDto loginRequest)
        {
            var userData = await _userRepository
                .GetUserByEmailOrLogin(loginRequest.EmailOrLogin);

            if (userData == null)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            if (!userData.IsEmailConfirmed)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.EMAIL_NOT_CONFIRMED,
                };
            }

            var userDto = _mapper.Map<UserDto>(userData);
            DateTime? suspendedDate = userDto.SuspendedDate;
            if (suspendedDate != null && suspendedDate.Value > DateTime.Now)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.SUSPENDED,
                    Message = $"{_config["Application:ErrorMessages:Suspended"]} to {suspendedDate}"
                };
            }

            string password = _mapper.Map<string>(loginRequest);
            string hashedPassword = Security.HashPassword(
                password,
                userData.PasswordSalt,
                _passwordPepper);

            if (!hashedPassword.Equals(userData.Password))
            {
                if (userData.LoginAttempts >= 3)
                {
                    userData.SuspendedDate = DateTime.Now.AddMinutes(_suspencionInMinutes);
                    userData.LoginAttempts = 0;
                    userData.RefreshToken = null;
                }
                else
                {
                    userData.LoginAttempts++;
                }

                if (!await _userRepository.UpdateUserDataAsync(userData))
                {
                    _logger.LogError($"Unable to save user login attempt: {userData}");
                }

                return new ServiceStatus<JwtDto>
                {
                    Status = Status.UNAUTHENTICATED,
                };
            }

            var accessTokenServiceStatus = _tokenAuthService.CreateAccessToken(userDto);
            var refreshTokenServiceStatus = _tokenAuthService.CreateRefreshToken();
            if (refreshTokenServiceStatus.Status != Status.SUCCESS)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.FAILURE,
                    Message = "Refresh token creation failure"
                };
            }

            if (accessTokenServiceStatus.Status != Status.SUCCESS)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.FAILURE,
                    Message = $"Access token creation failure. \n {accessTokenServiceStatus.Message}"
                };
            }

            userData.RefreshToken = refreshTokenServiceStatus.Result;
            userData.LoginAttempts = 0;
            userData.SuspendedDate = null;

            if (!await _userRepository.UpdateUserDataAsync(userData))
            {
                _logger.LogError($"Unable to update user data: {userData}");
            }

            return new ServiceStatus<JwtDto>
            {
                Status = Status.AUTHENTICATED,
                Result = new JwtDto
                {
                    AccessToken = accessTokenServiceStatus.Result!,
                    RefreshToken = refreshTokenServiceStatus.Result!,
                    Expires = _config.GetValue<int>("Jwt:ExpiriationInDays") * 24 * 60
                }
            };
        }

        public async Task<ServiceStatus<JwtDto>> RefreshUserTokensAsync(JwtDto jwt)
        {
            var serviceStatus = _tokenAuthService.GetTokenPrincipal(jwt);

            if (serviceStatus.Status != Status.SUCCESS)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.INVALID_ACCESS_TOKEN,
                    Message = serviceStatus.Message
                };
            }

            var userEmail = serviceStatus.Result!.Claims
                .Where(c => c.Type == ClaimTypes.Email)
                .Select(x => x.Value)
                .FirstOrDefault();
            if (userEmail == null)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            var userData = await _userRepository.GetUserByEmailOrLogin(userEmail);
            if (userData == null)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            var userDto = _mapper.Map<UserDto>(userData);
            DateTime? suspendedDate = userDto.SuspendedDate;
            if (suspendedDate != null && suspendedDate.Value > DateTime.Now)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.FORBIDDEN,
                    Message = $"{_config["Application:ErrorMessages:Suspended"]} to {suspendedDate}"
                };
            }

            if (userData.RefreshToken != jwt.RefreshToken)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.INVALID_REFRESH_TOKEN,
                };
            }

            var accessTokenServiceStatus = _tokenAuthService.CreateAccessToken(userDto);
            var refreshTokenServiceStatus = _tokenAuthService.CreateRefreshToken();
            if (refreshTokenServiceStatus.Status != Status.SUCCESS)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.FAILURE,
                    Message = "Refresh token creation failure"
                };
            }

            if (accessTokenServiceStatus.Status != Status.SUCCESS)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.FAILURE,
                    Message = $"Access token creation failure. \n {accessTokenServiceStatus.Message}"
                };
            }

            userData.RefreshToken = refreshTokenServiceStatus.Result;
            userData.LoginAttempts = 0;
            userData.SuspendedDate = null;

            if (!await _userRepository.UpdateUserDataAsync(userData))
            {
                _logger.LogError($"Unable to update user data: {userData}");
            }

            return new ServiceStatus<JwtDto>
            {
                Status = Status.AUTHENTICATED,
                Result = new JwtDto
                {
                    AccessToken = accessTokenServiceStatus.Result!,
                    RefreshToken = refreshTokenServiceStatus.Result!,
                    Expires = _config.GetValue<int>("Jwt:ExpiriationInDays") * 24 * 60

                }
            };
        }
    }
}
