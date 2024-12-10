using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices.PaymentService
{
    public interface IPaymentDbService
    {
        public Task<IEnumerable<Payment>?> GetBudgetPaymentsAsync(Guid guid, int page, int pageSize);
        public Task<Payment?> GetPaymentAsync(Guid guid);
    }
}
