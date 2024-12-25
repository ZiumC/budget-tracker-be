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
            string? orderBy);
        public Task<Guid?> CreateBudgetIncomeAsync(Income income);
        public Task<bool> UpdateIncomeDataAsync(Income newIncome);
    }
}
