using BudgetTracker.Models.DatabaseModels.Payment;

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
        public Task<Guid?> CreateBudgetPaymentEntityAsync(
            Payment newPayment,
            Guid idPaymentCategory,
            string? comment);
        public Task<Guid?> CreateBudgetPlannedPaymentEntityAsync(
            PlannedPayment newPlannedPayment,
            Guid idPaymentCategory,
            string? comment);
        public Task<bool> UpdatPaymentBaseEntityDataWithAssignmentAsync(
            PaymentBase payment,
            Guid idPaymentCategory,
            string? comment);
        public Task<bool> UpdatPaymentBaseEntityDataAsync(PaymentBase payment);
        public Task<bool> DeletePaymentBaseEntity(PaymentBase payment);
    }
}
