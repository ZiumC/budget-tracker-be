using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.BusinessServices
{
    public interface IBudgetBusinessService
    {
        public Task<Guid?> CreateBudgetAsync(DateTime budgetDate);
        public Task<IEnumerable<GetBudgetDto>?> GetBudgetsAsync(
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy);
    }
}
