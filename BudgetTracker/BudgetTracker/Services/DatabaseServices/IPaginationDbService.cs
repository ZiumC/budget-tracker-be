namespace BudgetTracker.Services.DatabaseServices
{
    public interface IPaginationDbService
    {
        public Task<int> GetBudgetIncomesCountAsync(
            Guid guid,
            DateTime? fromDate,
            DateTime? toDate);
        public Task<int> GetBudgetPaymentsCountAsync(
            Guid guid,
            DateTime? fromDate,
            DateTime? toDate);
        public Task<int> GetBudgetPlannedPaymentsCountAsync(
            Guid guid,
            DateTime? fromDate,
            DateTime? toDate);
    }
}
