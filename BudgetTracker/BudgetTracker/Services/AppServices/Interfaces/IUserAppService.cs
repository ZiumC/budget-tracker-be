using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IUserAppService
    {
        public Task<ServiceStatus<bool>> RegisterUserAccount(RegisterDto register);
        public Task<ServiceStatus<bool>> ConfirmUserEmail();
    }
}
