using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.DatabaseModels.Income;
using BudgetTracker.Models.DatabaseModels.Payment;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        public Task<PaymentCategoryModel?> GetCategoryBaseEntityAsync(Guid guid);
        public Task<PaymentCategoryAssignmentModel?> GetPaymentAssignmentEntityAsyncByPaymentId(
            Guid guid);
        public Task<PaymentCategoryModel?> GetPaymentCategoryEntityAsync(
            Guid guid);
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
            Guid? paymentGuid);
        public Task<IEnumerable<IncomeCategoryModel>?> GetIncomeCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<IncomeCategoryModel?> GetIncomeCategoryEntityAsync(Guid guid);
        public Task<IncomeCategoryAssignmentModel?> GetIncomeAssignmentEntityAsync(Guid guid);
    }
}
