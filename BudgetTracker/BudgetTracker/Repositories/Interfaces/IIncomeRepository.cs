using BudgetTracker.Models.DatabaseModels.Income;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface IIncomeRepository
    {
        public Task<IncomeModel?> GetIncomeEntityAsync(Guid guid);
        public Task<IEnumerable<IncomeModel>?> GetBudgetIncomeEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<Dictionary<IncomeModel, IncomeCategoryAssignmentModel?>> GetBudgetIncomeWithAssignmentEntitiesAsync(
             Guid guid);
        public Task<Guid?> CreateBudgetIncomeEntityAsync(
            IncomeModel newIncome,
            Guid idIncomeCategory,
            string? assignmentComment);
        public Task<bool> UpdateIncomeEntityDataAsync(
            IncomeModel income,
            IncomeCategoryAssignmentModel? incomeCategoryAssignmentData);
        public Task<bool> DeleteIncomeEntityAsync(
            IncomeModel income,
            IncomeCategoryAssignmentModel? incomeCategoryAssignment);
        public Task<IncomeCategoryAssignmentModel?> GetIncomeAssignmentEntityAsync(Guid guid);
        public Task<bool> CreateIncomeAssignmentAsync(
                IncomeCategoryAssignmentModel newIncomeAssignment);
        public Task<Dictionary<IncomeModel, IncomeCategoryAssignmentModel?>> GetIncomeWithAssignmentEntitiesInRangeAsync(
            DateTime fromDate,
            DateTime toDate);

        public Task<IEnumerable<IncomeModel>> GetBudgetIncomesAsync(Guid guid);
        public Task<IEnumerable<IncomeModel>> GetIncomesWithSavingsInBudgetAsync(Guid guid);
        public Task<IEnumerable<IncomeModel>> GetIncomesWithSavingsInRangeAsync(
            DateTime fromDate,
            DateTime toDate);
    }
}
