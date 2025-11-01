using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Models.DatabaseModels.MainDb.Income;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        public Task<PaymentCategoryModel?> GetCategoryBaseEntityAsync(Guid? guid);
        public Task<PaymentCategoryAssignmentModel?> GetPaymentAssignmentEntityAsync(
            Guid paymentGuid);
        public Task<IEnumerable<Guid?>> GetPaymentCategoryAssignmentEntitiesAsync(
            Guid categoryGuid);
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
        public Task<bool> DeleteIncomeCategoryAsync(CategoryModel incomeCategory);
        public Task<bool> DeletePaymentCategoryAsync(
            CategoryModel paymentCategory,
            IEnumerable<Guid?> paymentGuids);
        public Task<IEnumerable<IncomeCategoryModel>?> GetIncomeCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<IncomeCategoryModel?> GetIncomeCategoryEntityAsync(Guid? guid);
        public Task<IncomeCategoryAssignmentModel?> GetIncomeAssignmentEntityAsync(Guid? guid);
    }
}
