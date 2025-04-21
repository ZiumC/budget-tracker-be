using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.DatabaseModels.Payment;

namespace BudgetTracker.Services.DatabaseServices
{
    public interface ICategoryDbService
    {
        public Task<PaymentCategory?> GetPaymentCategoryEntityAsync(Guid id);
        public Task<PaymentCategoryAssignment> GetPaymentAssignmentEntityAsync(
            Guid id);
        public Task<IEnumerable<PaymentCategory>?> GetNeedsCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<IEnumerable<PaymentCategory>?> GetWantsCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<IEnumerable<PaymentCategory>?> GetSavingCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<Guid> CreateCategoryBaseEntityAsync(CategoryBase categoryBase);
        public Task<bool> UpdateCategoryBaseEntityDataAsync(CategoryBase categoryBase);

    }
}
