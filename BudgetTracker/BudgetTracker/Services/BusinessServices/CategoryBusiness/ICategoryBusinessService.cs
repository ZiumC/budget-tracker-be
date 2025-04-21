using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.BusinessServices.CategoryBusiness
{
    public interface ICategoryBusinessService
    {
        public Task<ServiceStatus<IEnumerable<GetPaymentCategoryDto>>>
            GetPaymentCategoriesAsync(
                string type,
                int page,
                int pageSize,
                string? orderBy,
                string? order);

        public Task<ServiceStatus<Guid>> CreatePaymentCategoryAsync(
            PostPaymentCategoryDto paymentCategoryDto);
        public Task<ServiceStatus<bool>> UpdatePaymentCategoryAsync(
            Guid guid,
            PutPaymentCategoryDto paymentCategoryDto);
    }
}
