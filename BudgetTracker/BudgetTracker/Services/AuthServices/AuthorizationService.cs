using AutoMapper;
using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Infrastructure.Security;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AuthServices.Interfaces;
using BudgetTracker.Services.EmailServices.Interfaces;
using Microsoft.AspNetCore.DataProtection;
using System.Security.Claims;

namespace BudgetTracker.Services.AuthServices
{
    public sealed class AuthorizationService : IAuthorizationService
    {
        private readonly IAuthorizationRepository _authRepository;
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly Security _security;
        private readonly string _passwordPepper;
        private readonly int _suspencionInMinutes;

        public AuthorizationService(
            ILogger<AuthorizationService> logger,
            IAuthorizationRepository authRepository,
            IUserRepository userRepository,
            IMapper mapper,
            IEmailService emailService,
            IDataProtectionProvider protector,
            IConfiguration config)
        {
            _authRepository = authRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _logger = logger;
            _config = config;
            _security = new Security(protector.CreateProtector("TotpSecrets.v1"));

            _passwordPepper = config["Application:PasswordPepper"]!;
            _suspencionInMinutes = config.GetValue<int>("Application:SuspencionInMinutes");
        }

        public async Task<ServiceStatus<bool>> RevocateTokenAsync(HttpContext context)
        {
            var jwt = TokenHandler.GetTokenFromContext(context);
            if (jwt == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:TokenNotExist"],
                    Result = false
                };
            }

            string[] token = jwt.AccessToken.Split(" ");
            bool result = await _authRepository.SaveTokenAsync(new BlackListTokenModel
            {
                Type = token.Length > 1 ? token[0] : null,
                AccessToken = token.Length > 1 ? token[1] : token[0],
                DateCreated = DateTime.Now,
            });

            if (!result)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"],
                    Result = false
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<JwtDto>> AuthenticateUserAsync(LoginDto loginRequest)
        {
            var userEntity = await _userRepository
                .GetUserByEmailOrLogin(loginRequest.EmailOrLogin);

            if (userEntity == null)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"]
                };
            }

            if (!userEntity.IsEmailConfirmed)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.EMAIL_NOT_CONFIRMED,
                    Message = _config["Application:ErrorMessages:EmailNotConfirmed"]
                };
            }

            var userDto = _mapper.Map<GetUserDto>(userEntity);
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
                userEntity.PasswordSalt,
                _passwordPepper);

            if (!hashedPassword.Equals(userEntity.Password))
            {
                if (userEntity.LoginAttempts >= 3)
                {
                    userEntity.SuspendedDate = DateTime.Now.AddMinutes(_suspencionInMinutes);
                    userEntity.LoginAttempts = 0;
                    userEntity.RefreshToken = null;
                }
                else
                {
                    userEntity.LoginAttempts++;
                }

                if (!await _userRepository.UpdateUserDataAsync(userEntity))
                {
                    _logger.LogError($"Unable to save user login attempt: {userEntity}");

                    return new ServiceStatus<JwtDto>
                    {
                        Status = Status.ENTITY_FAILURE,
                        Message = _config["Application:ErrorMessages:Failure"]
                    };
                }

                return new ServiceStatus<JwtDto>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"]
                };
            }

            if (userEntity.IsEnabled2Fa)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.SUCCESS_VERIFY_OTP
                };
            }

            var tokenHandler = new TokenHandler(_config);
            var accessToken = tokenHandler.CreateAccessToken(userDto);
            var refreshToken = tokenHandler.CreateRefreshToken();

            userEntity.RefreshToken = refreshToken;
            userEntity.LoginAttempts = 0;
            userEntity.SuspendedDate = null;

            bool isUserUpdated = await _userRepository
                .UpdateUserDataAsync(userEntity);
            if (!isUserUpdated)
            {
                _logger.LogError($"Unable to update user data: {userEntity}");

                return new ServiceStatus<JwtDto>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"]
                };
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

        public async Task<ServiceStatus<JwtDto>> VerifyOtpAsync(VerifyDto verifyOtp)
        {
            var userEntity = await _userRepository
                .GetUserByEmailOrLogin(verifyOtp.EmailOrLogin);
            if (userEntity == null)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"]
                };
            }

            if (!userEntity.IsEnabled2Fa || string.IsNullOrEmpty(userEntity.TotpSecret))
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Message = _config["Application:ErrorMessages:2FA:NotEnabled"]
                };
            }

            var code = _mapper.Map<string>(verifyOtp);
            if (string.IsNullOrEmpty(code))
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.OTP_INVALID_CODE,
                    Message = _config["Application:ErrorMessages:2FA:InvalidCode"]
                };
            }

            var secred = _security.UnprotectTotpSecret(userEntity.TotpSecret);
            bool isValid = _security.VerifyTotp(secred, code);
            if (!isValid)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.OTP_INVALID_CODE,
                    Message = _config["Application:ErrorMessages:2FA:InvalidCode"]
                };
            }

            var userDto = _mapper.Map<GetUserDto>(userEntity);

            var tokenHandler = new TokenHandler(_config);
            var accessToken = tokenHandler.CreateAccessToken(userDto);
            var refreshToken = tokenHandler.CreateRefreshToken();

            userEntity.RefreshToken = refreshToken;
            userEntity.LoginAttempts = 0;
            userEntity.SuspendedDate = null;

            bool isUserUpdated = await _userRepository
                .UpdateUserDataAsync(userEntity);
            if (!isUserUpdated)
            {
                _logger.LogError($"Unable to update user data: {userEntity}");
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"]
                };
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

        public async Task<ServiceStatus<JwtDto>> RefreshUserTokensAsync(HttpContext context)
        {
            var jwt = TokenHandler.GetTokenFromContext(context);
            if (jwt == null)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:TokenNotExist"],
                };
            }

            var tokenHandler = new TokenHandler(_config);
            ClaimsPrincipal tokenPrincipals;
            try
            {
                tokenPrincipals = tokenHandler.GetTokenPrincipal(jwt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"]
                };
            }

            var userEmail = tokenPrincipals.Claims
                .Where(c => c.Type == ClaimTypes.Email)
                .Select(x => x.Value)
                .FirstOrDefault();
            if (userEmail == null)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:Unauthorized"]
                };
            }

            var userData = await _userRepository.GetUserByEmailOrLogin(userEmail);
            if (userData == null)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"]
                };
            }

            var userDto = _mapper.Map<GetUserDto>(userData);
            DateTime? suspendedDate = userDto.SuspendedDate;
            if (suspendedDate != null && suspendedDate.Value > DateTime.Now)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.SUSPENDED,
                    Message = $"{_config["Application:ErrorMessages:Suspended"]} to {suspendedDate}"
                };
            }

            if (userData.RefreshToken != jwt.RefreshToken)
            {
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.INVALID_REFRESH_TOKEN,
                    Message = _config["Application:ErrorMessages:BrokenToken"]
                };
            }

            var accessToken = tokenHandler.CreateAccessToken(userDto);
            var refreshToken = tokenHandler.CreateRefreshToken();

            userData.RefreshToken = refreshToken;
            userData.LoginAttempts = 0;
            userData.SuspendedDate = null;

            bool isUserUpdated = await _userRepository
                .UpdateUserDataAsync(userData);
            if (!isUserUpdated)
            {
                _logger.LogError($"Unable to update user data: {userData}");
                return new ServiceStatus<JwtDto>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"]
                };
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

        public void SetAuthorizationCookies(JwtDto jwt, HttpContext context)
        {
            var cookieOptions = new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddMinutes(jwt.Expires),
                HttpOnly = true,
                IsEssential = true,
                Secure = true,
                SameSite = SameSiteMode.None
            };

            context.Response.Cookies
                .Append(
                    "AccessToken",
                    jwt.AccessToken,
                    cookieOptions);

            context.Response.Cookies
                .Append(
                    "RefreshToken",
                    jwt.RefreshToken,
                    cookieOptions);
        }

        public void DeleteAuthorizationCookies(HttpContext context)
        {
            if (context.Request.Cookies.ContainsKey("AccessToken"))
            {
                context.Response.Cookies.Delete("AccessToken");
            }

            if (context.Request.Cookies.ContainsKey("RefreshToken"))
            {
                context.Response.Cookies.Delete("RefreshToken");
            }
        }
    }
}
