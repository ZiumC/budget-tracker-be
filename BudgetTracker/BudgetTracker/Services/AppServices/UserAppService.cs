using AutoMapper;
using BudgetTracker.Infrastructure.Security;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class UserAppService : IUserAppService
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuthorizationRepository _authRepository;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;
        private readonly string _passwordPepper;
        private readonly int _challangeDaysValid;

        public UserAppService(
            IConfiguration config,
            IUserRepository userRepository,
            IAuthorizationRepository authRepository,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _authRepository = authRepository;
            _config = config;
            _mapper = mapper;

            _passwordPepper = config["Application:PasswordPepper"]!;
            _challangeDaysValid = config.GetValue<int>("Application:EmailChallangeValidInDays");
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
                var emailDetails = _mapper.Map<ChallangeEmailModel>(userToCreate);
                emailDetails.ChallangeCode = Security.GenerateChallangeCode();
                emailDetails.ExpiriationDate = DateTime.Now.AddDays(_challangeDaysValid);
                await _authRepository.SaveChallangeEmailAsync(emailDetails);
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
                .GetEmailToConfirmAsync(emailToConfirm);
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

        public async Task<ServiceStatus<bool>> RegenerateCodeAsync(HttpContext context)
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

            var challangeEmailEntity = await _authRepository
                .GetEmailToConfirmAsync(emailToConfirm);
            if (challangeEmailEntity == null)
            {
                //when challange code not exist in db and user email is not confirmed
                var emailDetails = _mapper.Map<ChallangeEmailModel>(userEntity);
                emailDetails.ChallangeCode = Security.GenerateChallangeCode();
                emailDetails.ExpiriationDate = DateTime.Now.AddDays(_challangeDaysValid);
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

            if (challangeEmailEntity.ExpiriationDate >= DateTime.Now)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_EXPIRED
                };
            }

            challangeEmailEntity.ExpiriationDate = DateTime.Now.AddDays(_challangeDaysValid);
            challangeEmailEntity.ChallangeCode = Security.GenerateChallangeCode();
            bool isChallangeUpdated = await _authRepository
                .UpdateChallangeEmailAsync(challangeEmailEntity);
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
