using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.BusinessServices
{
    public interface IBudgetBusinessService
    {
        public Task<GetBudgetDto?> GetBudgetAsync(Guid guid);
        public Task<Guid?> CreateBudgetAsync(DateTime budgetDate);
        public Task<IEnumerable<GetBudgetDto>?> GetBudgetsAsync(
            int page,
            int pageSize,
            string? fromDate,
            string? toDate,
            string? orderBy);
    }
}
