using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Models.DatabaseModels.MainDb;

namespace BudgetTracker.Services.EmailServices.Interfaces
{
    public interface IEmailService
    {
        public Task SendChallangeEmailAsync(
            UserModel user,
            ChallangeEmailModel challange);
        public Task ResendChallangeEmailAsync(
            UserModel user,
            ChallangeEmailModel challange);
        public Task SendChallangePasswordAsync(
            UserModel user,
            ChallangePasswordModel challange,
            bool otpWasPresent);
        public Task ResendChallangePasswordAsync(
            UserModel user,
            ChallangePasswordModel challange);
        public Task ChangeEmailAsync(
            UserModel user,
            string newEmail,
            ChallangeEmailModel challange);
    }
}
