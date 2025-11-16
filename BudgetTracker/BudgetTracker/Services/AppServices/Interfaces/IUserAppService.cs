using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.User;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IUserAppService
    {
        public Task<ServiceStatus<bool>> InitializeUserRegistrationAsync(RegisterUserDto register);
        public Task<ServiceStatus<bool>> CompleteUserRegistrationAsync(ChallangeEmailDto challangeEmail);
        public Task<ServiceStatus<bool>> ResendEmailCodeAsync(string email);
        public Task<ServiceStatus<bool>> InitializeResetUserPasswordAsync(ResetPasswordDto resetPasswordRequest);
        public Task<ServiceStatus<bool>> CompleteResetUserPasswordAsync(
            string email,
            string challangePassword);
        public Task<ServiceStatus<bool>> InitializeUserEmailChangeAsync(
            ChangeUserEmailDto changeEmail,
            HttpContext context);
        public Task<ServiceStatus<bool>> CompleteUserEmailChangeAsync(
            string code,
            HttpContext context);
        public Task<ServiceStatus<bool>> ChangePasswordAsync(
            ChangeUserPasswordDto changePassword,
            HttpContext context);
        public Task<ServiceStatus<GetUserDto>> GetUserProfileAsync(HttpContext context);
    }
}
