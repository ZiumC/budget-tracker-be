namespace BudgetTracker.Repositories.Interfaces
{
    public interface IPaginationRepository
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
        public Task<int> GetNeedsCategoriesCountAsync();
        public Task<int> GetWantsCategoriesCountAsync();
        public Task<int> GetSavingsCategoriesCountAsync();
        public Task<int> GetIncomeCategoriesCountAsync();
    }
}
