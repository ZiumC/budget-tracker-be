using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices
{
    public interface IIncomeDbService
    {
        public Task<IncomeModel?> GetIncomeEntityAsync(Guid guid);
        public Task<IEnumerable<IncomeModel>?> GetBudgetIncomeEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<Guid?> CreateBudgetIncomeEntityAsync(IncomeModel newIncome);
        public Task<bool> UpdateIncomeEntityDataAsync(IncomeModel income);
        public Task<bool> DeleteIncomeEntityAsync(IncomeModel income);
    }
}
