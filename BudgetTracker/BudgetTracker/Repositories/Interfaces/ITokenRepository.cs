using BudgetTracker.Models.DatabaseModels.AuthorizationDb;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface ITokenRepository
    {
        public Task<bool> SaveToken(JwtTokenModel token);
    }
}
