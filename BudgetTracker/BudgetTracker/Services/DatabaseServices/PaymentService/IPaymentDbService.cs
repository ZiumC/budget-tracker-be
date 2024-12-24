using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Services.DatabaseServices.PaymentService
{
    public interface IPaymentDbService
    {
        public Task<Payment?> GetPaymentAsync(Guid guid);
        public Task<IEnumerable<Payment>?> GetBudgetPaymentsAsync(
            Guid guid,
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy);
        public Task<Guid?> CreateBudgetPaymentAsync(Payment payment);
        public Task<bool> UpdatPaymentDataAsync(Guid guid, Payment newPayment);
    }
}
