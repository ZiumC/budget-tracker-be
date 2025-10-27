using BudgetTracker.Models.DatabaseModels.MainDb;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface IUserRepository
    {
        public Task<UserModel?> GetUserByEmailOrLogin(string emailOrLogin);
        public Task<bool> UpdateUserData(UserModel user);
        public Task<bool> IsUserAuthorizedToBudgetAsync(Guid budgetGuid, Guid userGuid);
    }
}
