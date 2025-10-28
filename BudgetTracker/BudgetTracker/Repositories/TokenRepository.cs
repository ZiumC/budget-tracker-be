using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        private readonly TokenDbContext _tokenDbContext;

        public TokenRepository(TokenDbContext tokenDbContext)
        {
            _tokenDbContext = tokenDbContext;
        }

        public async Task<JwtTokenModel?> GetBlackListedTokenAsync(string token)
        {
            return await _tokenDbContext.JwtToken
                       .Where(t => token.Contains(t.AccessToken))
                       .FirstOrDefaultAsync();
        }

        public async Task<bool> SaveTokenAsync(JwtTokenModel token)
        {
            _tokenDbContext.JwtToken.Add(token);
            await _tokenDbContext.SaveChangesAsync();
            return true;
        }
    }
}
