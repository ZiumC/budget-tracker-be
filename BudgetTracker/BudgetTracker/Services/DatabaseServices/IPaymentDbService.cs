using BudgetTracker.Models.DatabaseModel;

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
        public Task<bool> UpdatPaymentBaseEntityDataAsync(PaymentBase payment);
        public Task<bool> DeletePaymentBaseEntity(PaymentBase payment);
        public Task<bool> UpdatPlannedPaymentEntityDataAsync(PlannedPayment plannedPayment);
        public Task<bool> DeletePlannedPaymentEntity(PlannedPayment plannedPayment);
    }
}
