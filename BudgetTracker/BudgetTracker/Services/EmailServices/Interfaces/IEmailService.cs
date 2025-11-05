using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Models.DatabaseModels.MainDb;

namespace BudgetTracker.Services.EmailServices.Interfaces
{
    public interface IEmailService
    {
        public Task<ServiceStatus<bool>> SendEmailChallangeCode(
            UserModel user,
            ChallangeEmailModel challange);
    }
}
