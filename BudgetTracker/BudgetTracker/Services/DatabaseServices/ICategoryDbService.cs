using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.DatabaseModels.Payment;

namespace BudgetTracker.Services.DatabaseServices
{
    public interface ICategoryDbService
    {
        public Task<PaymentCategoryModel?> GetPaymentCategoryEntityAsync(Guid id);
        public Task<PaymentCategoryAssignmentModel> GetPaymentAssignmentEntityAsync(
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

    }
}
