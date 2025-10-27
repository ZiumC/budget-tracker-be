using BudgetTracker.Infrastructure.Type;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Records;

namespace BudgetTracker.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        public Task<RegularPaymentModel?> GetPaymentEntityAsync(Guid guid);
        public Task<PlannedPaymentModel?> GetPlannedPaymentEntityAsync(Guid guid);
        public Task<PaymentCategoryAssignmentModel?> GetPaymentBaseAssignmentAsync(
            Guid guid);
        public Task<IEnumerable<PaymentCategory>> GetBudgetPaymentCategoryEntitiesAsync(
            Guid guid);
        public Task<IEnumerable<PaymentCategory>> GetBudgetPaymentCategoryEntitiesInRangeAsync(
            DateTime from,
            DateTime to);
        public Task<IEnumerable<RegularPaymentModel>?> GetBudgetPaymentEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order);
        public Task<IEnumerable<PlannedPaymentModel>?> GetBudgetPlannedPaymentEntitiesAsync(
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
            PaymentCategoryEnum type);
        public Task<IEnumerable<PaymentsAssignmentsCategories>> GePaidPaymentsInBudgetRangeAsync(
            DateTime fromDate,
            DateTime toDate,
            PaymentCategoryEnum type);
    }
}
