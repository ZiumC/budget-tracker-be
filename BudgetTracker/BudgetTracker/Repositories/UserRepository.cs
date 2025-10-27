using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels.MainDb;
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
                .FirstOrDefaultAsync();

            if (result == null)
            {
                result = await _mainDbContext.User
                    .Where(u => u.Login.Equals(emailOrLogin))
                    .FirstOrDefaultAsync();
            }

            return result;
        }

        public async Task<bool> IsUserAuthorizedToBudgetAsync(Guid budgetGuid, Guid userGuid)
        {
            var userBudget = await _mainDbContext.Budget
                .Where(b => b.Id == budgetGuid && b.IdUser == userGuid)
                .FirstOrDefaultAsync();

            return userBudget != null;
        }

        public async Task<bool> UpdateUserData(UserModel user)
        {
            _mainDbContext.User.Update(user);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }
    }
}
