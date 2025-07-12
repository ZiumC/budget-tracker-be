using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IPaginationAppService
    {
        public Task<ServiceStatus<ReturnPageDto>> GetBudgetPaymentsPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate);
        public Task<ServiceStatus<ReturnPageDto>> GetBudgetIncomesPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate);
        public Task<ServiceStatus<ReturnPageDto>> GetBudgetPlannedPaymentsPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate);
        public Task<ServiceStatus<ReturnPageDto>> GetCategoryPagesAsync(
            string type,
            int pageSize);
        public Task<ServiceStatus<ReturnPageDto>> GetIncomeCategoryPagesAsync(
            int pageSize);
    }
}
