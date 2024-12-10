using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices.BudgetService
{
    public interface IBudgetDbService
    {
        public Task<IEnumerable<Payment>?> GetBudgetPaymentsAsync(Guid guid, int page, int pageSize);
        public Task<IEnumerable<Income>?> GetBudgetIncomesAsync(Guid guid, int page, int pageSize);
    }
}
