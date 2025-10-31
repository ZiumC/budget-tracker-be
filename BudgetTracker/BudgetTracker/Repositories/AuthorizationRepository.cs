using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Repositories
{
    public class AuthorizationRepository : IAuthorizationRepository
    {
        private readonly AuthorizationDbContext _tokenDbContext;

        public AuthorizationRepository(AuthorizationDbContext tokenDbContext)
        {
            _tokenDbContext = tokenDbContext;
        }

        public async Task<bool> DeleteChallangeEmailModelAsync(ChallangeEmailModel challangeEmail)
        {
            _tokenDbContext.ChallangeEmail.Remove(challangeEmail);
            await _tokenDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<BlackListTokenModel?> GetBlackListedTokenAsync(string token)
        {
            return await _tokenDbContext.BlackListToken
                       .Where(t => token.Contains(t.AccessToken))
                       .FirstOrDefaultAsync();
        }

        public async Task<ChallangeEmailModel?> GetEmailToConfirmAsync(string email)
        {
            return await _tokenDbContext.ChallangeEmail
                .Where(c => c.Email.Equals(email))
                .OrderByDescending(c => c.ExpiriationDate)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> SaveEmailToConfirmationAsync(ChallangeEmailModel email)
        {
            _tokenDbContext.ChallangeEmail.Add(email);
            await _tokenDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SaveTokenAsync(BlackListTokenModel token)
        {
            _tokenDbContext.BlackListToken.Add(token);
            await _tokenDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateEmailToConfirmAsync(ChallangeEmailModel email)
        {
            _tokenDbContext.ChallangeEmail.Update(email);
            await _tokenDbContext.SaveChangesAsync();
            return true;
        }
    }
}
