using AutoMapper;
using BudgetTracker.Infrastructure.Security;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;
using BudgetTracker.Services.EmailServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class UserAppService : IUserAppService
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuthorizationRepository _authRepository;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly string _passwordPepper;
        private readonly int _emailChallangeValidInMunutes;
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
            _mapper = mapper;
            _logger = logger;
            _emailService = emailService;

            _passwordPepper = config["Application:PasswordPepper"]!;
            _emailChallangeValidInMunutes = config.GetValue<int>("Application:EmailChallangeValidInMinutes");
            _useSmtp = config.GetValue<bool>("Application:Smtp:UseSmtp");
        }

        public async Task<ServiceStatus<bool>> RegisterUserAccountAsync(RegisterUserDto register)
        {
            var userByEmail = await _userRepository.GetUserByEmailOrLogin(register.Email);
            var userByLogin = await _userRepository.GetUserByEmailOrLogin(register.Login);
            if (userByEmail != null || userByLogin != null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.CONFLICT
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
                emailChallange.ChallangeCode = Security.GenerateChallangeCode();
                emailChallange.ExpiriationDate = DateTime.Now.AddMinutes(_emailChallangeValidInMunutes);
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
                    }
                }
            }
            else
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS
            };
        }

        public async Task<ServiceStatus<bool>> ConfirmUserEmailAsync(
            ChallangeEmailDto challangeEmailDto,
            HttpContext context)
        {
            string? emailToConfirm = context.Request.Headers["x-email-confirm"];
            if (string.IsNullOrEmpty(emailToConfirm))
            {
                emailToConfirm = challangeEmailDto.Email;
            }

            if (string.IsNullOrEmpty(emailToConfirm))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND
                };
            }

            var userEntity = await _userRepository
                .GetUserByEmailOrLogin(emailToConfirm);
            if (userEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND
                };
            }

            var challangeEntity = await _authRepository
                .GetChallangeEmailAsync(emailToConfirm);
            if (challangeEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND
                };
            }

            if (challangeEntity.ExpiriationDate < DateTime.Now)
            {
                await _authRepository
                    .DeleteChallangeEmailModelAsync(challangeEntity);

                var newChallange = _mapper.Map<ChallangeEmailModel>(userEntity);
                newChallange.ChallangeCode = Security.GenerateChallangeCode();
                newChallange.ExpiriationDate = DateTime.Now.AddDays(_emailChallangeValidInMunutes);
                await _authRepository.SaveChallangeEmailAsync(newChallange);

                if (_useSmtp)
                {
                    try
                    {
                        await _emailService.ResendChallangeEmailAsync(userEntity, newChallange);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Exception occured during email send {ex.Message}");
                    }
                }

                return new ServiceStatus<bool>
                {
                    Status = Status.EXPIRED
                };
            }

            if (!challangeEntity.ChallangeCode.Equals(challangeEmailDto.Code))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.EMAIL_NOT_CONFIRMED
                };
            }

            userEntity.IsEmailConfirmed = true;
            var updatedResult = await _userRepository
                .UpdateUserDataAsync(userEntity);
            if (!updatedResult)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE
                };
            }

            await _authRepository
               .DeleteChallangeEmailModelAsync(challangeEntity);

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS
            };
        }

        public async Task<ServiceStatus<bool>> RegenerateEmailCodeAsync(HttpContext context)
        {
            string? emailToConfirm = context.Request.Headers["x-email-confirm"];
            if (string.IsNullOrEmpty(emailToConfirm))
            {
                emailToConfirm = context.Request.Cookies["EmailConfirm"];
            }

            if (string.IsNullOrEmpty(emailToConfirm))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND
                };
            }

            var userEntity = await _userRepository
                .GetUserByEmailOrLogin(emailToConfirm);
            if (userEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND
                };
            }

            var challangeEntity = await _authRepository
                .GetChallangeEmailAsync(emailToConfirm);
            if (challangeEntity != null || userEntity.IsEmailConfirmed)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE
                };
            }

            var newChallange = _mapper.Map<ChallangeEmailModel>(userEntity);
            newChallange.ChallangeCode = Security.GenerateChallangeCode();
            newChallange.ExpiriationDate = DateTime.Now.AddDays(_emailChallangeValidInMunutes);
            bool isChallangeSaved = await _authRepository.SaveChallangeEmailAsync(newChallange);

            if (_useSmtp)
            {
                try
                {
                    await _emailService.ResendChallangeEmailAsync(userEntity, newChallange);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Exception occured during email send {ex.Message}");
                }
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS
            };
        }
    }
}
