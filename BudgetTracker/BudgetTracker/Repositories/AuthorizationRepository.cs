using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Repositories
{
    public class AuthorizationRepository : IAuthorizationRepository
    {
        private readonly AuthorizationDbContext _authDbContext;

        public AuthorizationRepository(AuthorizationDbContext tokenDbContext)
        {
            _authDbContext = tokenDbContext;
        }

        public async Task<bool> DeleteChallangeEmailModelAsync(ChallangeEmailModel challangeEmail)
        {
            _authDbContext.ChallangeEmail.Remove(challangeEmail);
            await _authDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteChallangePasswordModelAsync(ChallangePasswordModel challangePassword)
        {
            _authDbContext.ChallangePassword.Remove(challangePassword);
            await _authDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<BlackListTokenModel?> GetBlackListedTokenAsync(string token)
        {
            return await _authDbContext.BlackListToken
                       .Where(t => token.Contains(t.AccessToken))
                       .FirstOrDefaultAsync();
        }

        public async Task<ChallangeEmailModel?> GetChallangeEmailAsync(string email)
        {
            return await _authDbContext.ChallangeEmail
                .Where(c => c.Email.Equals(email))
                .OrderByDescending(c => c.ExpiriationDate)
                .FirstOrDefaultAsync();
        }

        public async Task<ChallangePasswordModel?> GetChallangePasswordAsync(string email)
        {
            return await _authDbContext.ChallangePassword
                .Where(c => c.Email.Equals(email))
                .OrderByDescending(c => c.ExpiriationDate)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> SaveChallangeEmailAsync(ChallangeEmailModel email)
        {
            _authDbContext.ChallangeEmail.Add(email);
            await _authDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SaveChallangePasswordAsync(ChallangePasswordModel password)
        {
            _authDbContext.ChallangePassword.Add(password);
            await _authDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SaveTokenAsync(BlackListTokenModel token)
        {
            _authDbContext.BlackListToken.Add(token);
            await _authDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateChallangeEmailAsync(ChallangeEmailModel email)
        {
            _authDbContext.ChallangeEmail.Update(email);
            await _authDbContext.SaveChangesAsync();
            return true;
        }
    }
}
