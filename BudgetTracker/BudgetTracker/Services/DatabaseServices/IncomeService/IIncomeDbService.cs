using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices.IncomeService
{
    public interface IIncomeDbService
    {
        public Task<Income?> GetIncomeAsync(Guid guid);
        public Task<IEnumerable<Income>?> GetBudgetIncomesAsync(
            Guid guid,
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy);
        public Task<Guid?> CreateBudgetIncomeAsync(Income income);
        public Task<bool> UpdateIncomeDataAsync(Guid guid, Income newIncome);
    }
}
