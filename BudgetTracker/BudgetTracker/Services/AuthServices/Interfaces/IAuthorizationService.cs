using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.Auth;

namespace BudgetTracker.Services.AuthServices.Interfaces
{
    public interface IAuthorizationService
    {
        public Task<ServiceStatus<JwtDto>> AuthenticateUserAsync(LoginDto loginRequest);
        public Task<ServiceStatus<JwtDto>> VerifyOtpAsync(VerifyDto verifyOtp);
        public Task<ServiceStatus<JwtDto>> RefreshUserTokensAsync(HttpContext context);
        public Task<ServiceStatus<bool>> RevocateTokenAsync(HttpContext context);
        public void SetAuthorizationCookies(JwtDto jwt, HttpContext context);
        public void DeleteAuthorizationCookies(HttpContext context);
    }
}
