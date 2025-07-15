using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.DatabaseModels.Income;
using BudgetTracker.Models.DatabaseModels.Payment;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        public Task<PaymentCategoryModel?> GetPaymentCategoryEntityAsync(Guid guid);
        public Task<PaymentCategoryAssignmentModel?> GetPaymentAssignmentEntityAsync(
            Guid id);
        public Task<IEnumerable<PaymentCategoryModel>?> GetNeedsCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<IEnumerable<PaymentCategoryModel>?> GetWantsCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<IEnumerable<PaymentCategoryModel>?> GetSavingCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<Guid> CreateCategoryBaseEntityAsync(CategoryModel categoryBase);
        public Task<bool> UpdateCategoryBaseEntityDataAsync(CategoryModel categoryBase);
        public Task<bool> DeleteCategoryBaseAsync(CategoryModel categoryBase);
        public Task<IEnumerable<IncomeCategoryModel>?> GetIncomeCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<IncomeCategoryModel?> GetIncomeCategoryEntityAsync(Guid guid);
        public Task<IncomeCategoryAssignmentModel?> GetIncomeAssignmentEntityAsync(Guid guid);
    }
}
