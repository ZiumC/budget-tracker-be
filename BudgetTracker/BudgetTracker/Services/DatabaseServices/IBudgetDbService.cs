using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices
{
    public interface IBudgetDbService
    {
        public Task<IEnumerable<Payment>?> GetBudgetPaymentsAsync(Guid guid, int page, int pageSize);
    }
}
