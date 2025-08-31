using BudgetTracker.Infrastructure.Type;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Models.Records;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        public Task<PaymentModel?> GetPaymentEntityAsync(Guid guid);
        public Task<PlannedPayment?> GetPlannedPaymentEntityAsync(Guid guid);
        public Task<PaymentCategoryAssignmentModel?> GetPaymentBaseAssignmentAsync(
            Guid guid);
        public Task<Dictionary<PaymentModel, PaymentCategoryAssignmentModel?>> GetBudgetReguralPaymentWithAssignmentEntitiesAsync(
            Guid guid);
        public Task<Dictionary<PlannedPayment, PaymentCategoryAssignmentModel?>> GetBudgetPlannedPaymentWithAssignmentEntitiesAsync(
            Guid guid);
        public Task<Dictionary<PaymentModel, PaymentCategoryAssignmentModel?>> GetReguralPaymentWithAssignmentEntitiesInRangeAsync(
            DateTime from,
            DateTime to);
        public Task<Dictionary<PlannedPayment, PaymentCategoryAssignmentModel?>> GetPlannedPaymentWithAssignmentEntitiesInRangeAsync(
            DateTime from,
            DateTime to);
        public Task<IEnumerable<PaymentModel>?> GetBudgetPaymentEntitiesAsync(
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
        public Task<Guid?> CreateBudgetPaymentBaseEntityAsync(
            PaymentBase newPaymentBase,
            Guid idPaymentCategory,
            string? comment);
        public Task<bool> UpdatPaymentBaseEntityAsync(
            PaymentBase payment,
            PaymentCategoryAssignmentModel? newCategoryAssignmentData);
        public Task<bool> UpdatPaymentStatusEntityAsync(PaymentBase payment);

        public Task<bool> DeletePaymentBaseAsync(
            PaymentBase payment,
            PaymentCategoryAssignmentModel? newCategoryAssignmentData);

        public Task<bool> CreatePaymentAssignmentAsync(
            PaymentCategoryAssignmentModel newPaymentAssignment);
        public Task<IEnumerable<PaymentBase>> GetBudgetPaymentsBaseAsync(Guid guid);
        public Task<IEnumerable<PaymentsAssignmentsCategories>> GetPaidPaymentsInBudgetAsync(
            Guid guid,
            CategoryType type);
        public Task<IEnumerable<PaymentsAssignmentsCategories>> GePaidPaymentsInBudgetRangeAsync(
            DateTime fromDate,
            DateTime toDate,
            CategoryType type);
    }
}
