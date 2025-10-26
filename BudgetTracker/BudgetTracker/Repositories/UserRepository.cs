using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly MainDbContext _mainDbContext;

        public UserRepository(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }

        public async Task<UserModel?> GetUserByEmailOrLogin(string emailOrLogin)
        {
            var result = await _mainDbContext.User
                .Where(u => u.Email.Equals(emailOrLogin))
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (result == null)
            {
                result = await _mainDbContext.User
                    .Where(u => u.Login.Equals(emailOrLogin))
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
            }

            return result;
        }
    }
}
