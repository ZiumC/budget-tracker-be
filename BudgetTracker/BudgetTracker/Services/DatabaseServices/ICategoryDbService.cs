using BudgetTracker.Models.DatabaseModels.Payment;

namespace BudgetTracker.Services.DatabaseServices
{
    public interface ICategoryDbService
    {
        public Task<PaymentCategory?> GetPaymentCategoryEntityAsync(Guid id);
    }
}
