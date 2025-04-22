using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IPaginationAppService
    {
        public Task<ReturnPageDto> GetBudgetPaymentsPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate);
        public Task<ReturnPageDto> GetBudgetIncomesPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate);
        public Task<ReturnPageDto> GetBudgetPlannedPaymentsPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate);
    }
}
