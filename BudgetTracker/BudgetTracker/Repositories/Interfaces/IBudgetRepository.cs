using BudgetTracker.Infrastructure.Type;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.DatabaseModels.Income;
using BudgetTracker.Models.Records;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface IBudgetRepository
    {
        public Task<BudgetModel?> GetBudgetEntityAsync(Guid guid);
        public Task<IEnumerable<BudgetModel>?> GetBudgetEntitiesAsync(
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order);
        public Task<IEnumerable<BudgetModel>?> GetBudgetEntitiesAsync(
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order);
        public Task<Guid> CreateBudgetEntityAsync(BudgetModel newBudget);
        public Task<bool> UpdateBudgetEntityDataAsync(BudgetModel budget);
        public Task<bool> DeleteBudgetEntityAsync(BudgetModel budget);
        public Task<int> GetBudgetsCountAsync();
        public Task<decimal> GetBudgetIncomeWageSumAsync(Guid guid);
        public Task<decimal> GetBudgetIncomeSavingsSumAsync(Guid guid);
        public Task<decimal> GetBudgetPlannedPaymentEstimatedSumAsync(Guid guid);
        public Task<decimal> GetBudgetPlannedPaymentRealPriceSumAsync(Guid guid);
        public Task<decimal> GetBudgetRegularPaymentPriceSumAsync(Guid guid);
        public Task<decimal> GetBudgetRegularPaymentRefundSumAsync(Guid guid);
        public Task<IEnumerable<IncomeModel>> GetIncomesWithSavingsInBudgetAsync(Guid guid);
        public Task<IEnumerable<IncomeModel>> GetIncomesWithSavingsInRangeAsync(
            DateTime fromDate,
            DateTime toDate);
        public Task<IEnumerable<PaymentsAssignmentsCategories>> GetPaidPaymentsInBudgetAsync(
            Guid guid,
            CategoryType type);
        public Task<IEnumerable<PaymentsAssignmentsCategories>> GePaidPaymentsInBudgetRangeAsync(
            DateTime fromDate,
            DateTime toDate,
            CategoryType type);

    }
}
