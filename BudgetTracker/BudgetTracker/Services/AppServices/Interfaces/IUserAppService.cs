using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IUserAppService
    {
        public Task<ServiceStatus<JwtDto>> AuthenticateUserAsync(LoginDto loginRequest);
        public Task<ServiceStatus<JwtDto>> RefreshUserTokensAsync(JwtDto jwt);
    }
}
