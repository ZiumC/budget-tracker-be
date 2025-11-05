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
        private readonly int _challangeMinutesValid;

        public UserAppService(
            IConfiguration config,
            IEmailService emailService,
            IUserRepository userRepository,
            IAuthorizationRepository authRepository,
            IMapper mapper,
            ILogger<UserAppService> logger)
        {
            _userRepository = userRepository;
            _authRepository = authRepository;
            _mapper = mapper;
            _logger = logger;
            _emailService = emailService;

            _passwordPepper = config["Application:PasswordPepper"]!;
            _challangeMinutesValid = config.GetValue<int>("Application:EmailChallangeValidInMinutes");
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
                emailChallange.ExpiriationDate = DateTime.Now.AddMinutes(_challangeMinutesValid);
                await _authRepository.SaveChallangeEmailAsync(emailChallange);

                try
                {
                    await _emailService.SendConfirmEmailAsync(userToCreate, emailChallange);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Exception occured during email send {ex.Message}");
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

            var challangeEmailEntity = await _authRepository
                .GetChallangeEmailAsync(emailToConfirm);
            if (challangeEmailEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND
                };
            }

            if (challangeEmailEntity.ExpiriationDate < DateTime.Now)
            {
                await _authRepository
                    .DeleteChallangeEmailModelAsync(challangeEmailEntity);
                return new ServiceStatus<bool>
                {
                    Status = Status.EXPIRED
                };
            }

            if (!challangeEmailEntity.ChallangeCode.Equals(challangeEmailDto.Code))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.EMAIL_NOT_CONFIRMED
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

            var deletedResult = await _authRepository
                .DeleteChallangeEmailModelAsync(challangeEmailEntity);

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

            if (userEntity.IsEmailConfirmed)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.VALIDATION_FAILURE
                };
            }

            var challangeEntity = await _authRepository
                .GetChallangeEmailAsync(emailToConfirm);
            if (challangeEntity == null)
            {
                //when challange code not exist in db and user email is not confirmed
                var emailDetails = _mapper.Map<ChallangeEmailModel>(userEntity);
                emailDetails.ChallangeCode = Security.GenerateChallangeCode();
                emailDetails.ExpiriationDate = DateTime.Now.AddDays(_challangeMinutesValid);
                bool isChallangeSaved = await _authRepository
                    .SaveChallangeEmailAsync(emailDetails);

                if (!isChallangeSaved)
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

            if (challangeEntity.ExpiriationDate >= DateTime.Now)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_EXPIRED
                };
            }

            challangeEntity.ExpiriationDate = DateTime.Now.AddDays(_challangeMinutesValid);
            challangeEntity.ChallangeCode = Security.GenerateChallangeCode();
            bool isChallangeUpdated = await _authRepository
                .UpdateChallangeEmailAsync(challangeEntity);
            if (!isChallangeUpdated)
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
    }
}
