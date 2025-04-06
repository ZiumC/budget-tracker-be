using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.DatabaseModels;

namespace BudgetTracker.Services.DatabaseServices
{
    public interface IPaymentDbService
    {
        public Task<Payment?> GetPaymentEntityAsync(Guid guid);
        public Task<PlannedPayment?> GetPlannedPaymentEntityAsync(Guid guid);
        public Task<IEnumerable<Payment>?> GetBudgetPaymentEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<IEnumerable<PlannedPayment>?> GetBudgetPlannedPaymentEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<Guid?> CreateBudgetPaymentEntityAsync(Payment newPayment);
        public Task<Guid?> CreateBudgetPlannedPaymentEntityAsync(PlannedPayment newPlannedPayment);
        public Task<bool> UpdatPaymentEntityDataAsync(Payment payment);
        public Task<bool> UpdatPlannedPaymentEntityDataAsync(PlannedPayment plannedPayment);
        public Task<bool> DeletePaymentEntity(Payment payment);
        public Task<bool> DeletePlannedPaymentEntity(PlannedPayment plannedPayment);
        //public Task<int> GetBudgetPaymentsCountAsync(
        //    Guid guid,
        //    DateTime? fromDate,
        //    DateTime? toDate);
    }
}
