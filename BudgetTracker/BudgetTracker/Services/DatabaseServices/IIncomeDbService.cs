using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices
{
    public interface IIncomeDbService
    {
        public Task<Income?> GetIncomeEntityAsync(Guid guid);
        public Task<IEnumerable<Income>?> GetBudgetIncomeEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order);
        public Task<Guid?> CreateBudgetIncomeEntityAsync(Income newIncome);
        public Task<bool> UpdateIncomeEntityDataAsync(Income income);
        public Task<bool> DeleteIncomeEntityAsync(Income income);
        public Task<int> GetBudgetIncomesCountAsync(
            Guid guid,
            DateTime? fromDate,
            DateTime? toDate);
    }
}
