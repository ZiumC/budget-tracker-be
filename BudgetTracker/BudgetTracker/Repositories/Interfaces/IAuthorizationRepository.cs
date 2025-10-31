using BudgetTracker.Models.DatabaseModels.AuthorizationDb;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface IAuthorizationRepository
    {
        public Task<BlackListTokenModel?> GetBlackListedTokenAsync(string token);
        public Task<bool> SaveTokenAsync(BlackListTokenModel token);
        public Task<bool> SaveEmailToConfirmationAsync(ChallangeEmailModel email);
        public Task<bool> UpdateEmailToConfirmAsync(ChallangeEmailModel email);
        public Task<ChallangeEmailModel?> GetEmailToConfirmAsync(string email);
        public Task<bool> DeleteChallangeEmailModelAsync(ChallangeEmailModel challangeEmail);
    }
}
