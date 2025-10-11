using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.Statistics;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IStatisticsAppService
    {
        public Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetBudgetIncomeStatisticsAsync(
            Guid guid);
        public Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetBudgetReguralPaymentStatisticsAsync(
            Guid guid);
        public Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetBudgetPlannedPaymentStatisticsAsync(
            Guid guid);
        public Task<ServiceStatus<GetStatisticsSumDto>> GetBudgetSumAsync(
            Guid guid);
        public Task<ServiceStatus<IEnumerable<GetBudgetStatisticsSumDto>>> GetBudgetSumInRangeAsync(
            string? fromDate,
            string? toDate);
        public Task<ServiceStatus<GetCategoryStatisticsSumDto>> GetBudgetCategoryStatisticsAsync(
            Guid guid);
        public Task<ServiceStatus<GetCategoryStatisticsSumDto>> GetBudgetCategoryStatisticsInRangeAsync(
            string? fromDate,
            string? toDate);
    }
}
