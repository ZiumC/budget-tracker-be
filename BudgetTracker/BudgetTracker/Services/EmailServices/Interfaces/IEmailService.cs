using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Models.DatabaseModels.MainDb;

namespace BudgetTracker.Services.EmailServices.Interfaces
{
    public interface IEmailService
    {
        public Task SendEmailChallangeCodeAsync(
            UserModel user,
            ChallangeEmailModel challange);
    }
}
