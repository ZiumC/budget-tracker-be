using BudgetTracker.Models.DatabaseModels.AuthorizationDb;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface IAuthorizationRepository
    {
        public Task<BlackListTokenModel?> GetBlackListedTokenAsync(string token);
        public Task<bool> SaveTokenAsync(BlackListTokenModel token);
        public Task<bool> SaveEmailToConfirmation(ChallangeEmailModel email);
    }
}
