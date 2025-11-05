using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Models.DatabaseModels.MainDb;

namespace BudgetTracker.Services.EmailServices.Interfaces
{
    public interface IEmailService
    {
        public Task SendConfirmEmailAsync(
            UserModel user,
            ChallangeEmailModel challangeCode);
        public Task SendTemporaryPasswordAsync(
            UserModel user,
            ChallangePasswordModel challangePassword,
            bool otpWasPresent);
        public Task ResendTemporaryPassword(
            UserModel user,
            ChallangePasswordModel challangePassword);
    }
}
