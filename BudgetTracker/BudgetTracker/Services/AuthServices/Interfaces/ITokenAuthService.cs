using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;

namespace BudgetTracker.Services.AuthServices.Interfaces
{
    public interface ITokenAuthService
    {
        public Task<ServiceStatus<JwtDto>> AuthenticateUserAsync(LoginDto loginRequest);
        public Task<ServiceStatus<JwtDto>> RefreshUserTokensAsync(JwtDto jwt);
        public Task<ServiceStatus<bool>> RevocateTokenAsync(HttpContext context);
    }
}
