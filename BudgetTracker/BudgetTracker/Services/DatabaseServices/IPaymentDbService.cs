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
        public Task<bool> UpdatPaymentBaseEntityAsync(
            PaymentBase payment,
            PaymentCategoryAssignment newCategoryAssignmentData);
        public Task<bool> UpdatPaymentStatusEntityAsync(PaymentBase payment);

        /// <summary>
        /// Accepts PaymentCategoryAssignment not PaymentBase because between 
        /// objects is relation PaymentBase<-PaymentCategoryAssignment. This 
        /// relation has CASCADE deleting when PaymentCategoryAssignment is deleted.
        /// </summary>
        /// <param name="categorytAssignment">PaymentCategoryAssignment</param>
        /// <returns>bool</returns>
        public Task<bool> DeletePaymentBaseAsync(
            PaymentCategoryAssignment categorytAssignment);
    }
}
