using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IUserAppService
    {
        public Task<ServiceStatus<bool>> RegisterUserAccountAsync(RegisterUserDto register);
        public Task<ServiceStatus<bool>> ConfirmUserEmailAsync(
            ChallangeEmailDto challangeEmail,
            HttpContext context);
        public Task<ServiceStatus<bool>> RegenerateEmailCodeAsync(HttpContext context);
    }
}
