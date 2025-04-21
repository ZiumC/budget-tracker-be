using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.BusinessServices
{
    public interface ICategoryBusinessService
    {
        public Task<IEnumerable<GetPaymentCategoryDto>?> GetPaymentCategoriesAsync(
            string type,
            int page,
            int pageSize,
            string? orderBy,
            string? order);

        public Task<Guid?> CreatePaymentCategoryAsync(PostPaymentCategoryDto paymentCategoryDto);
        public Task<bool?> UpdatePaymentCategoryAsync(
            Guid guid,
            PutPaymentCategoryDto paymentCategoryDto);
    }
}
