using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class UserAppService : IUserAppService
    {

        public UserAppService()
        {
        }

        public Task<ServiceStatus<bool>> ConfirmUserEmail()
        {
            throw new NotImplementedException();
        }

        public Task<ServiceStatus<bool>> RegisterUserAccount()
        {
            throw new NotImplementedException();
        }
    }
}
