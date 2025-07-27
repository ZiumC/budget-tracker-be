using BudgetTracker.Infrastructure.Status;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IStatisticsAppService
    {
        public Task<ServiceStatus<Dictionary<string, decimal>>> GetBudgetIncomeStatisticsAsync(
            Guid guid);
    }
}
