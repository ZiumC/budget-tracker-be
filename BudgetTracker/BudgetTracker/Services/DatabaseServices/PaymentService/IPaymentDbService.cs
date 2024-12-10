using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices.PaymentService
{
    public interface IPaymentDbService
    {
        public Task<Payment?> GetPaymentAsync(Guid guid);
    }
}
