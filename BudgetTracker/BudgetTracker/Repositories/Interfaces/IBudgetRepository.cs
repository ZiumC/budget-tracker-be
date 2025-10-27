using BudgetTracker.Models.DatabaseModels.MainDb;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface IBudgetRepository
    {
        public Task<BudgetModel?> GetBudgetEntityAsync(Guid guid);
        public Task<IEnumerable<BudgetModel>?> GetBudgetEntitiesAsync(
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order);
        public Task<IEnumerable<BudgetModel>> GetBudgetEntitiesAsync(
            DateTime fromDate,
            DateTime toDate);
        public Task<IEnumerable<BudgetModel>?> GetBudgetEntitiesAsync(
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order);
        public Task<Guid> CreateBudgetEntityAsync(BudgetModel newBudget);
        public Task<bool> UpdateBudgetEntityDataAsync(BudgetModel budget);
        public Task<bool> DeleteBudgetEntityAsync(BudgetModel budget);
        public Task<int> GetBudgetsCountAsync();
    }
}
