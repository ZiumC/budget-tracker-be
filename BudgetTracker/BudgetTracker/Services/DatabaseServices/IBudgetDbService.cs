using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices
{
    public interface IBudgetDbService
    {
        public Task<Budget?> GetBudgetEntityAsync(Guid guid);
        public Task<IEnumerable<Budget>?> GetBudgetEntitiesAsync(
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order);
        public Task<IEnumerable<Budget>?> GetBudgetEntitiesAsync(
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order);
        public Task<Guid> CreateBudgetEntityAsync(Budget newBudget);
        public Task<bool> UpdateBudgetEntityDataAsync(Budget budget);
        public Task<bool> DeleteBudgetEntityAsync(Budget budget);
        public Task<int> GetBudgetsCountAsync();
    }
}
