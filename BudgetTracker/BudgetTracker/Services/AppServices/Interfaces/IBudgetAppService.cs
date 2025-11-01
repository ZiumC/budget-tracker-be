using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IBudgetAppService
    {
        public Task<ServiceStatus<GetBudgetDto>> GetBudgetAsync(
            Guid guid);
        public Task<ServiceStatus<IEnumerable<GetBudgetDto>>> GetBudgetsAsync(
            int page,
            int pageSize,
            string? fromDate,
            string? toDate,
            string? orderBy,
            string? order);
        public Task<ServiceStatus<Guid>> CreateBudgetAsync(
            DateTime budgetDate,
            string? userId);
        public Task<ServiceStatus<IEnumerable<GetIncomeDto>>> GetBudgetIncomesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<ServiceStatus<Guid>> CreateBudgetIncomeAsync(
            Guid guid,
            PostIncomeDto newIncomeDto,
            string? userId);
        public Task<ServiceStatus<IEnumerable<GetReguralPaymentDto>>> GetBudgetPaymentsAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<ServiceStatus<IEnumerable<GetPlannedPaymentDto>>> GetBudgetPlannedPaymentsAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<ServiceStatus<Guid>> CreateBudgetPaymentAsync(
            Guid guid,
            PostReguralPaymentDto newPaymentDto,
            string? userId);
        public Task<ServiceStatus<Guid>> CreateBudgetPlannedPaymentAsync(
            Guid guid,
            PostPlannedPaymentDto newPlannedPaymentDto,
            string? userId);
        public Task<ServiceStatus<bool>> UpdateBudgetAsync(
            Guid guid,
            PutBudgetDto budgetDto);
        public Task<ServiceStatus<bool>> DeleteBudgetAsync(Guid guid);
    }
}
