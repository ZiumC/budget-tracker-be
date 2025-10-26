using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IUserAppService
    {
        public Task<ServiceStatus<UserDto>> AuthenticateUserAsync(LoginDto loginRequest);
    }
}
