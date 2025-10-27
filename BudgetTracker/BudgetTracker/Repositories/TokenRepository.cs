using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Repositories.Interfaces;

namespace BudgetTracker.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        private readonly TokenDbContext _tokenDbContext;

        public TokenRepository(TokenDbContext tokenDbContext)
        {
            _tokenDbContext = tokenDbContext;
        }

        public async Task<bool> SaveToken(JwtTokenModel token)
        {
            _tokenDbContext.JwtToken.Add(token);
            await _tokenDbContext.SaveChangesAsync();
            return true;
        }
    }
}
