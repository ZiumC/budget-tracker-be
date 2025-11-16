using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Infrastructure.Security;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;
using BudgetTracker.Services.EmailServices.Interfaces;
using System.Security.Claims;

namespace BudgetTracker.Services.AppServices
{
    public class UserAppService : IUserAppService
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuthorizationRepository _authRepository;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly string _passwordPepper;
        private readonly bool _useSmtp;

        public UserAppService(
            IConfiguration config,
            IUserRepository userRepository,
            IAuthorizationRepository authRepository,
            IMapper mapper,
            IEmailService emailService,
            ILogger<UserAppService> logger)
        {
            _userRepository = userRepository;
            _authRepository = authRepository;
            _config = config;
            _mapper = mapper;
            _logger = logger;
            _emailService = emailService;

            _passwordPepper = config["Application:PasswordPepper"]!;
            _useSmtp = config.GetValue<bool>("Application:Smtp:UseSmtp");
        }

        public async Task<ServiceStatus<bool>> InitializeUserRegistrationAsync(RegisterUserDto register)
        {
            var userByEmail = await _userRepository.GetUserByEmailOrLogin(register.Email);
            var userByLogin = await _userRepository.GetUserByEmailOrLogin(register.Login);
            if (userByEmail != null || userByLogin != null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.CONFLICT,
                    Message = _config["Application:ErrorMessages:RegisterAccount:Conflict"],
                    Result = false
                };
            }
            var passwordSalt = Security.GenerateSalt();
            var userToCreate = _mapper.Map<UserModel>(register);

            string hashedPassword = Security.HashPassword(
                userToCreate.Password,
                passwordSalt,
                _passwordPepper);

            userToCreate.PasswordSalt = passwordSalt;
            userToCreate.Password = hashedPassword;

            var result = await _userRepository.CreateUserAsync(userToCreate);
            if (result)
            {
                var emailChallange = _mapper.Map<ChallangeEmailModel>(userToCreate);

                string challangeCode = _config.GetValue<bool>("Application:IsDev") ?
                     DbSeed.MockCode :
                     Security.GenerateChallangeCode();

                emailChallange.ChallangeCode = challangeCode;
                emailChallange.ExpiriationDate = DateTime.Now
                    .AddMinutes(_config.GetValue<int>("Application:EmailChallangeValidInMinutes"));
                emailChallange.LockDate = DateTime.Now
                    .AddMinutes(_config.GetValue<int>("Application:LockInMinutes"));
                await _authRepository.SaveChallangeEmailAsync(emailChallange);

                if (_useSmtp)
                {
                    try
                    {
                        await _emailService.SendChallangeEmailAsync(userToCreate, emailChallange);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Exception occured during email send {ex.Message}");

                        return new ServiceStatus<bool>
                        {
                            Status = Status.ENTITY_FAILURE,
                            Message = _config["Application:ErrorMessages:Failure"],
                            Result = true
                        };
                    }
                }
            }
            else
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

        public async Task<ServiceStatus<bool>> CompleteUserRegistrationAsync(ChallangeEmailDto challangeEmailDto)
        {
            var emailToConfirm = _mapper.Map<string>(
                challangeEmailDto,
                opt => opt.Items["Field"] = "email");

            var userEntity = await _userRepository
                .GetUserByEmailOrLogin(emailToConfirm);
            if (userEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:ConfirmEmail:NotFound"],
                    Result = false
                };
            }

            var challangeEntity = await _authRepository
                .GetChallangeEmailAsync(emailToConfirm);
            if (challangeEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:ConfirmEmail:NotToConfirm"],
                    Result = false
                };
            }

            if (!string.IsNullOrEmpty(challangeEntity.NewEmail))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.INVALID_OPERATION,
                    Message = _config["Application:ErrorMessages:ConfirmEmail:InvalidOperation"],
                    Result = false
                };
            }

            var code = _mapper.Map<string>(
                challangeEmailDto,
                opt => opt.Items["Field"] = "code");
            if (!challangeEntity.ChallangeCode.Equals(code))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.EMAIL_NOT_CONFIRMED,
                    Message = _config["Application:ErrorMessages:ConfirmEmail:Invalid"],
                    Result = false
                };
            }

            if (challangeEntity.ExpiriationDate < DateTime.Now)
            {
                string challangeCode = _config.GetValue<bool>("Application:IsDev") ?
                     DbSeed.MockCode :
                     Security.GenerateChallangeCode();

                challangeEntity.ChallangeCode = challangeCode;
                challangeEntity.ExpiriationDate = DateTime.Now
                    .AddMinutes(_config.GetValue<int>("Application:EmailChallangeValidInMinutes"));
                challangeEntity.LockDate = DateTime.Now
                    .AddMinutes(_config.GetValue<int>("Application:LockInMinutes"));
                await _authRepository.UpdateChallangeEmailAsync(challangeEntity);

                return new ServiceStatus<bool>
                {
                    Status = Status.EXPIRED,
                    Message = _config["Application:ErrorMessages:ConfirmEmail:Expired"],
                    Result = false
                };
            }

            userEntity.IsEmailConfirmed = true;
            var updatedResult = await _userRepository
                .UpdateUserDataAsync(userEntity);
            if (!updatedResult)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"],
                    Result = false
                };
            }

            await _authRepository
               .DeleteChallangeEmailModelAsync(challangeEntity);

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<bool>> ResendEmailCodeAsync(string email)
        {
            string userEmail = _mapper.Map<string>(email);

            var userEntity = await _userRepository
                .GetUserByEmailOrLogin(userEmail);
            if (userEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:ResendEmail:NotFound"],
                    Result = false
                };
            }

            var challangeEntity = await _authRepository
                .GetChallangeEmailAsync(userEmail);
            if (challangeEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:ResendEmail:NotToConfirm"],
                    Result = false
                };
            }

            if (challangeEntity.LockDate > DateTime.Now)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.LOCKED,
                    Message = $"{_config["Application:ErrorMessages:ResendEmail:ResendLock"]} {challangeEntity.LockDate}",
                    Result = false
                };
            }

            challangeEntity.LockDate = DateTime.Now
                .AddMinutes(_config.GetValue<int>("Application:LockInMinutes"));

            if (!await _authRepository.UpdateChallangeEmailAsync(challangeEntity))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"],
                    Result = true
                };
            }

            if (_useSmtp)
            {
                try
                {
                    await _emailService.ResendChallangeEmailAsync(userEntity, challangeEntity);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Exception occured during email send {ex.Message}");

                    return new ServiceStatus<bool>
                    {
                        Status = Status.ENTITY_FAILURE,
                        Message = _config["Application:ErrorMessages:Failure"],
                        Result = true
                    };
                }
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<bool>> InitializeResetUserPasswordAsync(ResetPasswordDto resetPasswordRequest)
        {
            var email = _mapper.Map<string>(
                resetPasswordRequest,
                opt => opt.Items["Field"] = "email");
            var login = _mapper.Map<string>(
                resetPasswordRequest,
                opt => opt.Items["Field"] = "login");

            var userEntity = await _userRepository
                .GetUserByEmailOrLogin(email);
            if (userEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"],
                    Result = false
                };
            }

            if (!userEntity.Login.Equals(login) ||
                !userEntity.Email.Equals(email))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"],
                    Result = false
                };
            }

            DateTime? suspendedDate = userEntity.SuspendedDate;
            if (suspendedDate != null && suspendedDate.Value > DateTime.Now)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.SUSPENDED,
                    Message = $"{_config["Application:ErrorMessages:Suspended"]} to {suspendedDate}",
                    Result = false
                };
            }

            var challangeEntity = await _authRepository
                .GetChallangePasswordAsync(email);
            if (challangeEntity != null)
            {

                if (challangeEntity.ExpiriationDate > DateTime.Now)
                {
                    return new ServiceStatus<bool>
                    {
                        Status = Status.CONFLICT,
                        Message = _config["Application:ErrorMessages:Password:AlreadyActive"],
                        Result = false
                    };
                }
                else
                {
                    await _authRepository
                        .DeleteChallangePasswordModelAsync(challangeEntity);
                }
            }

            var newPassword = _mapper.Map<string>(
                resetPasswordRequest,
                opt => opt.Items["Field"] = "pass");

            var salt = Security.GenerateSalt();
            var hashedPassword = Security
                .HashPassword(newPassword, salt, _passwordPepper);

            string challangePassword = _config.GetValue<bool>("Application:IsDev") ?
                DbSeed.MockPassword :
                Security.GeneratePassword();

            var newPasswordChallenge = _mapper.Map<ChallangePasswordModel>(userEntity);
            newPasswordChallenge.PasswordSalt = salt;
            newPasswordChallenge.HashedPassword = hashedPassword;
            newPasswordChallenge.ChallangePassword = challangePassword;
            newPasswordChallenge.ExpiriationDate = DateTime.Now
                .AddMinutes(_config.GetValue<int>("Application:PassChallangeValidInMinutes"));

            await _authRepository.SaveChallangePasswordAsync(newPasswordChallenge);
            if (_useSmtp)
            {
                try
                {
                    await _emailService.SendChallangePasswordAsync(
                        userEntity,
                        newPasswordChallenge,
                        userEntity.IsEnabled2Fa);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Exception occured during email send {ex.Message}");

                    return new ServiceStatus<bool>
                    {
                        Status = Status.ENTITY_FAILURE,
                        Message = _config["Application:ErrorMessages:Failure"],
                        Result = true
                    };
                }
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<bool>> CompleteResetUserPasswordAsync(
            string email,
            string challengePassword)
        {
            var userEmail = _mapper.Map<string>(email);
            var challengePass = _mapper.Map<string>(challengePassword);

            var challengeEntity = await _authRepository
                .GetChallangePasswordAsync(userEmail);
            if (challengeEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:Password:ChallangeNotFound"],
                    Result = false
                };
            }

            var userEntity = await _userRepository
                .GetUserByEmailOrLogin(userEmail);
            if (userEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Password:Unauthorized"],
                    Result = false
                };
            }

            DateTime? suspendedDate = userEntity.ChangeSuspendedDate;
            if (suspendedDate > DateTime.Now)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.SUSPENDED,
                    Message = $"{_config["Application:ErrorMessages:ChangeSuspended"]} {suspendedDate}",
                    Result = false
                };
            }

            if (!challengeEntity.ChallangePassword.Equals(challengePass))
            {
                if (userEntity.ChangeAttempts >= 3)
                {
                    userEntity.ChangeSuspendedDate = DateTime.Now
                        .AddMinutes(_config.GetValue<int>("Application:ChangeSuspencionInMunuites"));
                    userEntity.ChangeAttempts = 0;
                }
                else
                {
                    userEntity.ChangeAttempts++;
                }

                if (!await _userRepository.UpdateUserDataAsync(userEntity))
                {
                    _logger.LogError($"Unable to save user login attempt: {userEntity}");

                    return new ServiceStatus<bool>
                    {
                        Status = Status.ENTITY_FAILURE,
                        Message = _config["Application:ErrorMessages:Failure"]
                    };
                }

                return new ServiceStatus<bool>
                {
                    Status = Status.PASS_NOT_CONFIRMED,
                    Message = _config["Application:ErrorMessages:Password:Invalid"],
                    Result = false
                };
            }

            if (challengeEntity.ExpiriationDate < DateTime.Now)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.EXPIRED,
                    Message = _config["Application:ErrorMessages:Password:Expired"],
                    Result = false
                };
            }

            userEntity.PasswordSalt = challengeEntity.PasswordSalt;
            userEntity.Password = challengeEntity.HashedPassword;
            userEntity.IsEnabled2Fa = false;
            userEntity.TotpSecret = null;
            userEntity.ChangeSuspendedDate = null;
            userEntity.ChangeAttempts = 0;

            bool updatedResult = await _userRepository
                .UpdateUserDataAsync(userEntity);
            if (!updatedResult)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"],
                    Result = false
                };
            }

            await _authRepository
                .DeleteChallangePasswordModelAsync(challengeEntity);

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<bool>> ChangePasswordAsync(
            ChangeUserPasswordDto changePassword,
            HttpContext context)
        {
            string password = _mapper.Map<string>(
                changePassword,
                context => context.Items["Field"] = "pass");
            string newPassword = _mapper.Map<string>(
                changePassword,
                context => context.Items["Field"] = "newPass");

            if (password.Equals(newPassword))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Message = _config["Application:ErrorMessages:Password:PasswordsEquals"],
                    Result = false
                };
            }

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

            ClaimsPrincipal tokenPrincipals;
            var tokenHandler = new TokenHandler(_config);
            try
            {
                tokenPrincipals = tokenHandler.GetTokenPrincipal(jwt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return new ServiceStatus<bool>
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
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"],
                    Result = false
                };
            }

            var userEntity = await _userRepository.GetUserByEmailOrLogin(userEmail);
            if (userEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"],
                    Result = false
                };
            }

            DateTime? changeSuspendedDate = userEntity.ChangeSuspendedDate;
            if (changeSuspendedDate.HasValue && changeSuspendedDate.Value > DateTime.Now)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.SUSPENDED,
                    Message = $"{_config["Application:ErrorMessages:Password:Suspended"]} to {changeSuspendedDate}",
                    Result = false
                };
            }

            string hashedCurrentPassword = Security.HashPassword(
                password,
                userEntity.PasswordSalt,
                _passwordPepper);

            if (!hashedCurrentPassword.Equals(userEntity.Password))
            {
                if (userEntity.ChangeAttempts >= 3)
                {
                    userEntity.ChangeSuspendedDate = DateTime.Now
                        .AddMinutes(_config.GetValue<int>("Application:PassChangeSuspencionInMunuites"));
                    userEntity.ChangeAttempts = 0;
                }
                else
                {
                    userEntity.ChangeAttempts++;
                }

                if (!await _userRepository.UpdateUserDataAsync(userEntity))
                {
                    _logger.LogError($"Unable to save user change attempt: {userEntity}");
                }

                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"],
                    Result = false
                };
            }

            string salt = Security.GenerateSalt();
            userEntity.Password = Security.HashPassword(
                newPassword,
                salt,
                _passwordPepper);

            userEntity.PasswordSalt = salt;
            userEntity.ChangeSuspendedDate = null;
            userEntity.ChangeAttempts = 0;
            bool isUserUpdated = await _userRepository
                .UpdateUserDataAsync(userEntity);
            if (!isUserUpdated)
            {
                _logger.LogError($"Unable to update user data: {userEntity}");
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

        public async Task<ServiceStatus<GetUserDto>> GetUserProfileAsync(HttpContext context)
        {
            var jwt = TokenHandler.GetTokenFromContext(context);
            if (jwt == null)
            {
                return new ServiceStatus<GetUserDto>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:TokenNotExist"]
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
                return new ServiceStatus<GetUserDto>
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
                return new ServiceStatus<GetUserDto>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:NotFound"]
                };
            }

            var userEntity = await _userRepository.GetUserByEmailOrLogin(userEmail);
            if (userEntity == null)
            {
                return new ServiceStatus<GetUserDto>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:NotFound"]
                };
            }

            var challangeEmail = await _authRepository.GetChallangeEmailAsync(userEmail);
            var userProfile = _mapper.Map<GetUserDto>(userEntity);
            userProfile.hasEmailToConfirm = challangeEmail != null;

            return new ServiceStatus<GetUserDto>
            {
                Status = Status.SUCCESS,
                Result = userProfile
            };
        }

        public async Task<ServiceStatus<bool>> InitializeUserEmailChangeAsync(
            ChangeUserEmailDto changeEmail,
            HttpContext context)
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

            var tokenHandler = new TokenHandler(_config);
            ClaimsPrincipal tokenPrincipals;
            try
            {
                tokenPrincipals = tokenHandler.GetTokenPrincipal(jwt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"],
                    Result = false
                };
            }

            var userEmail = tokenPrincipals.Claims
                .Where(c => c.Type == ClaimTypes.Email)
                .Select(x => x.Value)
                .FirstOrDefault();
            if (userEmail == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"],
                    Result = false
                };
            }

            if (userEmail.Equals(changeEmail.Email))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Message = _config["Application:ErrorMessages:ConfirmEmail:EmailsEquals"],
                    Result = false
                };
            }

            var userEntity = await _userRepository.GetUserByEmailOrLogin(userEmail);
            if (userEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"],
                    Result = false
                };
            }

            string password = Security.HashPassword(
                _mapper.Map<string>(changeEmail, opt => opt.Items["Field"] = "pass"),
                userEntity.PasswordSalt,
                _passwordPepper);

            if (!password.Equals(userEntity.Password))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"],
                    Result = false
                };
            }

            var challangeEntity = await _authRepository.GetChallangeEmailAsync(userEmail);
            if (challangeEntity != null)
            {
                if (challangeEntity.ExpiriationDate > DateTime.Now)
                {
                    return new ServiceStatus<bool>
                    {
                        Status = Status.VALIDATION_FAILURE,
                        Message = _config["Application:ErrorMessages:ConfirmEmail:AlreadyActive"],
                        Result = false
                    };
                }
                else
                {
                    await _authRepository
                        .DeleteChallangeEmailModelAsync(challangeEntity);
                }
            }

            string newEmail = _mapper.Map<string>(
                changeEmail,
                opt => opt.Items["Field"] = "email");

            var newEmailChallange = _mapper.Map<ChallangeEmailModel>(userEntity);
            newEmailChallange.NewEmail = newEmail;

            string challangeCode = _config.GetValue<bool>("Application:IsDev") ?
                 DbSeed.MockCode :
                 Security.GenerateChallangeCode();

            newEmailChallange.ChallangeCode = challangeCode;
            newEmailChallange.ExpiriationDate = DateTime.Now
                .AddMinutes(_config.GetValue<int>("Application:EmailChallangeValidInMinutes"));
            newEmailChallange.LockDate = DateTime.Now
                .AddMinutes(_config.GetValue<int>("Application:LockInMinutes"));
            await _authRepository.SaveChallangeEmailAsync(newEmailChallange);

            if (_useSmtp)
            {
                try
                {
                    await _emailService.ChangeEmailAsync(
                        userEntity,
                        newEmail,
                        newEmailChallange);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Exception occured during email send {ex.Message}");

                    return new ServiceStatus<bool>
                    {
                        Status = Status.ENTITY_FAILURE,
                        Message = _config["Application:ErrorMessages:Failure"],
                        Result = false
                    };
                }
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<bool>> CompleteUserEmailChangeAsync(
            string code,
            HttpContext context)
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

            var tokenHandler = new TokenHandler(_config);
            ClaimsPrincipal tokenPrincipals;
            try
            {
                tokenPrincipals = tokenHandler.GetTokenPrincipal(jwt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"],
                    Result = false
                };
            }

            var userEmail = tokenPrincipals.Claims
                .Where(c => c.Type == ClaimTypes.Email)
                .Select(x => x.Value)
                .FirstOrDefault();
            if (userEmail == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"],
                    Result = false
                };
            }

            var userEntity = await _userRepository
                .GetUserByEmailOrLogin(userEmail);
            if (userEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.UNAUTHORIZED,
                    Message = _config["Application:ErrorMessages:Unauthorized"],
                    Result = false
                };
            }

            var challengeEntity = await _authRepository
                .GetChallangeEmailAsync(userEmail);
            if (challengeEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Message = _config["Application:ErrorMessages:ConfirmEmail:NotToConfirm"],
                    Result = false
                };
            }

            DateTime? suspendedDate = userEntity.ChangeSuspendedDate;
            if (suspendedDate > DateTime.Now)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.SUSPENDED,
                    Message = $"{_config["Application:ErrorMessages:ChangeSuspended"]} {suspendedDate}",
                    Result = false
                };
            }

            if (!challengeEntity.ChallangeCode.Equals(code))
            {
                if (userEntity.ChangeAttempts >= 3)
                {
                    userEntity.ChangeSuspendedDate = DateTime.Now
                        .AddMinutes(_config.GetValue<int>("Application:ChangeSuspencionInMunuites"));
                    userEntity.ChangeAttempts = 0;
                }
                else
                {
                    userEntity.ChangeAttempts++;
                }

                if (!await _userRepository.UpdateUserDataAsync(userEntity))
                {
                    _logger.LogError($"Unable to save user login attempt: {userEntity}");

                    return new ServiceStatus<bool>
                    {
                        Status = Status.ENTITY_FAILURE,
                        Message = _config["Application:ErrorMessages:Failure"]
                    };
                }

                return new ServiceStatus<bool>
                {
                    Status = Status.EMAIL_NOT_CONFIRMED,
                    Message = _config["Application:ErrorMessages:ConfirmEmail:Invalid"],
                    Result = false
                };
            }

            if (challengeEntity.ExpiriationDate < DateTime.Now)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.EXPIRED,
                    Message = _config["Application:ErrorMessages:ConfirmEmail:Expired"],
                    Result = false
                };
            }

            if (string.IsNullOrEmpty(challengeEntity.NewEmail))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.INVALID_OPERATION,
                    Message = _config["Application:ErrorMessages:ConfirmEmail:IncalidOperation"],
                    Result = false
                };
            }

            userEntity.Email = challengeEntity.NewEmail;
            userEntity.IsEmailConfirmed = true;
            userEntity.ChangeSuspendedDate = null;
            userEntity.ChangeAttempts = 0;

            var updatedResult = await _userRepository
                .UpdateUserDataAsync(userEntity);
            if (!updatedResult)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Message = _config["Application:ErrorMessages:Failure"],
                    Result = false
                };
            }

            await _authRepository
               .DeleteChallangeEmailModelAsync(challengeEntity);

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }
    }
}
