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
        public Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetIncomeStatsInRangeAsync(
            string fromDate,
            string toDate);
        public Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetReguralPaymentStatsInRangeAsync(
            string fromDate,
            string toDate);
        public Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetPlannedPaymentStatsInRangeAsync(
            string fromDate,
            string toDate);
        public Task<ServiceStatus<GetStatsBaseSumDto>> GetBudgetSumAsync(
            Guid guid);
        public Task<ServiceStatus<GetCategoryStatsSumDto>> GetBudgetCategoryStatisticsAsync(Guid guid);
        public Task<ServiceStatus<GetCategoryStatsSumDto>> GetBudgetCategoryStatisticsAsync(
            string fromDate,
            string toDate);
    }
}
