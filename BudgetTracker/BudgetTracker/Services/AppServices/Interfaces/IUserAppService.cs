using BudgetTracker.Infrastructure.Status;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IUserAppService
    {
        public Task<ServiceStatus<bool>> RegisterUserAccount();
        public Task<ServiceStatus<bool>> ConfirmUserEmail();
    }
}
