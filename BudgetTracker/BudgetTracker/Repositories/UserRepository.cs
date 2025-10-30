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

        public async Task<bool> CreateUserAsync(UserModel userToCreate)
        {
            _mainDbContext.User.Add(userToCreate);
            await _mainDbContext.SaveChangesAsync();
            return true;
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

        public async Task<bool> UpdateUserDataAsync(UserModel user)
        {
            _mainDbContext.User.Update(user);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }
    }
}
