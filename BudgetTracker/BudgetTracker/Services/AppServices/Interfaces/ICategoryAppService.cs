using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface ICategoryAppService
    {
        public Task<ServiceStatus<IEnumerable<GetPaymentCategoryDto>>>
            GetPaymentCategoriesAsync(
                string type,
                int page,
                int pageSize,
                string? orderBy,
                string? order);

        public Task<ServiceStatus<Guid>> CreatePaymentCategoryAsync(
            PostPaymentCategoryDto paymentCategoryDto,
            string? userId);
        public Task<ServiceStatus<bool>> UpdatePaymentCategoryAsync(
            Guid guid,
            PutPaymentCategoryDto paymentCategoryDto);
        public Task<ServiceStatus<bool>> DeletePaymentCategoryAsync(Guid guid);

        public Task<ServiceStatus<IEnumerable<GetIncomeCategoryDto>>>
            GetIncomeCategoriesAsync(
                int page,
                int pageSize,
                string? orderBy,
                string? order);
        public Task<ServiceStatus<Guid>> CreateIncomeCategoryAsync(
            PostIncomeCategoryDto incomeCategoryDto,
            string? userId);
        public Task<ServiceStatus<bool>> UpdateIncomeCategoryAsync(
            Guid guid,
            PutIncomeCategoryDto incomeCategoryDto);
        public Task<ServiceStatus<bool>> DeleteIncomeCategoryAsync(Guid guid);
    }
}
