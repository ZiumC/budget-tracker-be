using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices.IncomeService
{
    public interface IIncomeDbService
    {
        public Task<Income?> GetIncomeAsync(Guid guid);
    }
}
