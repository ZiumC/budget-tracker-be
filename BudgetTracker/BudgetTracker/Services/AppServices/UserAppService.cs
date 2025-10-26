using AutoMapper;
using BudgetTracker.Infrastructure.Security;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;
using BudgetTracker.Services.AuthServices.Interfaces;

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
            if (suspendedDate.HasValue && suspendedDate.Value > DateTime.Now)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.FORBIDDEN
                };
            }

            string password = _mapper.Map<string>(loginRequest);
            string hashedPassword = Security.HashPassword(
                password,
                userData.PasswordSalt,
                _passwordPepper);

            if (!hashedPassword.Equals(userData.Password))
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.UNAUTHENTICATED,
                };
            }

            var accessToken = _tokenAuthService.CreateAccessToken(userDto);
            var refreshToken = _tokenAuthService.CreateRefreshToken();

            userData.RefreshToken = refreshToken;
            var isUpdated = await _userRepository
                .UpdateUserData(userData);

            if (!isUpdated)
            {
                _logger.LogError("Unable to save user refresh token");
            }

            return new ServiceStatus<JwtDto>
            {
                Status = Status.AUTHENTICATED,
                Result = new JwtDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    Expires = _config.GetValue<int>("Jwt:ExpiriationInDays") * 24 * 60
                }
            };
        }
    }
}
