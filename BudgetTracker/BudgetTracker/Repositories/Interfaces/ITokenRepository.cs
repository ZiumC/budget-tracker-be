using BudgetTracker.Models.DatabaseModels.AuthorizationDb;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface ITokenRepository
    {
        public Task<JwtTokenModel?> GetBlackListedTokenAsync(string token);
        public Task<bool> SaveTokenAsync(JwtTokenModel token);
    }
}
