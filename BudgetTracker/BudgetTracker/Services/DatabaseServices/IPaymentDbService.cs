using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices
{
    public interface IPaymentDbService
    {
        public Task<Payment?> GetPaymentEntityAsync(Guid guid);
        public Task<IEnumerable<Payment>?> GetBudgetPaymentEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order);
        public Task<Guid?> CreateBudgetPaymentEntityAsync(Payment newPayment);
        public Task<bool> UpdatPaymentEntityDataAsync(Payment payment);
        public Task<bool> DeletePaymentEntity(Payment payment);
        public Task<int> GetBudgetPaymentsCountAsync(
            Guid guid,
            DateTime? fromDate,
            DateTime? toDate);
    }
}
