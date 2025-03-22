using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.BusinessServices
{
    public interface IBudgetBusinessService
    {
        public Task<GetBudgetDto?> GetBudgetAsync(Guid guid);
        public Task<IEnumerable<GetBudgetDto>?> GetBudgetsAsync(
            int page,
            int pageSize,
            string? fromDate,
            string? toDate,
            string? orderBy,
            string? order);
        public Task<Guid?> CreateBudgetAsync(DateTime budgetDate);
        public Task<IEnumerable<GetIncomeDto>?> GetBudgetIncomesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<Guid?> CreateBudgetIncomeAsync(
            Guid guid,
            PostIncomeDto newIncomeDto);
        public Task<IEnumerable<GetPaymentDto>?> GetBudgetPaymentsAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<IEnumerable<GetPlannedPaymentDto>?> GetBudgetPlannedPaymentsAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<Guid?> CreateBudgetPaymentAsync(
            Guid guid,
            PostPaymentDto newPaymentDto);
        public Task<Guid?> CreateBudgetPlannedPaymentAsync(
            Guid guid,
            PostPlannedPaymentDto newPlannedPaymentDto);
        public Task<bool?> UpdateBudgetAsync(
            Guid guid,
            PutBudgetDto budgetDto);
        public Task<bool?> DeleteBudgetAsync(Guid guid);
        public Task<ReturnPageDto> GetBudgetPages(int pageSize);
        public Task<ReturnPageDto> GetBudgetPaymentPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate);
        public Task<ReturnPageDto> GetBudgetIncomesPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate);
    }
}
