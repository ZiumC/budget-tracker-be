using BudgetTracker.Models.DatabaseModels.AuthorizationDb;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface IAuthorizationRepository
    {
        public Task<BlackListTokenModel?> GetBlackListedTokenAsync(string token);
        public Task<bool> SaveTokenAsync(BlackListTokenModel token);
        public Task<bool> SaveChallangeEmailAsync(ChallangeEmailModel email);
        public Task<bool> UpdateChallangeEmailAsync(ChallangeEmailModel email);
        public Task<ChallangeEmailModel?> GetChallangeEmailAsync(string email);
        public Task<bool> DeleteChallangeEmailModelAsync(ChallangeEmailModel challangeEmail);
        public Task<bool> SaveChallangePasswordAsync(ChallangePasswordModel password);
        public Task<ChallangePasswordModel?> GetChallangePasswordAsync(string email);
        public Task<bool> DeleteChallangePasswordModelAsync(ChallangePasswordModel challangePassword);
    }
}
