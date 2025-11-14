using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.User;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IUserAppService
    {
        public Task<ServiceStatus<bool>> RegisterUserAccountAsync(RegisterUserDto register);
        public Task<ServiceStatus<bool>> ConfirmUserEmailAsync(ChallangeEmailDto challangeEmail);
        public Task<ServiceStatus<bool>> ResendEmailCodeAsync(string email);
        public Task<ServiceStatus<bool>> ResetPasswordAsync(ResetPasswordDto resetPasswordRequest);
        public Task<ServiceStatus<bool>> SetPasswordAsync(SetPasswordDto setPasswordRequest);
        public Task<ServiceStatus<bool>> ChangeEmailAsync(
            ChangeUserEmailDto changeEmail,
            HttpContext context);
        public Task<ServiceStatus<bool>> ChangePasswordAsync(
            ChangeUserPasswordDto changePassword,
            HttpContext context);
        public Task<ServiceStatus<GetUserDto>> GetUserProfileAsync(HttpContext context);
    }
}
