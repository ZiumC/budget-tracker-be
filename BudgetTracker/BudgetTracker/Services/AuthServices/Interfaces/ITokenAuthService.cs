using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;
using System.Security.Claims;

namespace BudgetTracker.Services.AuthServices.Interfaces
{
    public interface ITokenAuthService
    {
        public ServiceStatus<string> CreateRefreshToken();
        public ServiceStatus<string> CreateAccessToken(UserDto user);
        public ServiceStatus<ClaimsPrincipal> GetTokenPrincipal(JwtDto jwt);
        public Task<ServiceStatus<bool>> RevocateTokenAsync(HttpContext context);
    }
}
