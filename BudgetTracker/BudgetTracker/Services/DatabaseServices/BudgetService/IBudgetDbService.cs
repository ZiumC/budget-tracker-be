using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices.BudgetService
{
    public interface IBudgetDbService
    {
        public Task<Budget?> GetBudgetAsync(Guid guid);
        public Task<IEnumerable<Budget>?> GetBudgetsAsync(
            int page, 
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy);
    }
}
