using AutoMapper;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class UserAppService : IUserAppService
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;

        public UserAppService(
            IMapper mapper,
            IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<ServiceStatus<UserDto>> AuthenticateUserAsync(LoginDto loginRequest)
        {
            var userData = await _userRepository
                .GetUserByEmailOrLogin(loginRequest.EmailOrLogin);

            if (userData == null)
            {
                return new ServiceStatus<UserDto>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            if (!userData.IsEmailConfirmed)
            {
                return new ServiceStatus<UserDto>
                {
                    Status = Status.EMAIL_NOT_CONFIRMED,
                };
            }

            string password = _mapper.Map<string>(loginRequest);
            if (!password.Equals(userData.Password))
            {
                return new ServiceStatus<UserDto>
                {
                    Status = Status.UNAUTHENTICATED,
                };
            }

            var userDto = _mapper.Map<UserDto>(userData);

            DateTime? suspendedDate = userData.SuspendedDate;
            if (suspendedDate.HasValue && suspendedDate.Value > DateTime.Now)
            {
                return new ServiceStatus<UserDto>
                {
                    Status = Status.FORBIDDEN
                };
            }

            return new ServiceStatus<UserDto>
            {
                Status = Status.AUTHENTICATED,
                Result = _mapper.Map<UserDto>(userData)
            };
        }
    }
}
