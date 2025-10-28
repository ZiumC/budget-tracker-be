using BudgetTracker.Models.DatabaseModels.MainDb;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface IUserRepository
    {
        public Task<UserModel?> GetUserByEmailOrLogin(string emailOrLogin);
        public Task<bool> UpdateUserDataAsync(UserModel user);
    }
}
