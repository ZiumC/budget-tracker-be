using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices.BudgetService
{
    public interface IBudgetDbService
    {
        public Task<Budget?> GetBudgetAsync(Guid guid);
    }
}
