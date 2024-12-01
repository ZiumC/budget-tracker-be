using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices
{
    public interface IPaymentDbService
    {
        public Task<Payment?> GetPaymentAsync(Guid guid);
    }
}
