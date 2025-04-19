using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.BusinessServices
{
    public interface IPaymentBusinessService
    {
        public Task<GetReguralPaymentDto?> GetPaymentAsync(Guid guid);
        public Task<bool?> UpdatePaymentAsync(
            Guid guid,
            PutReguralPaymentDto paymentDto);
        public Task<bool?> UpdatePlannedPaymentAsync(
            Guid guid,
            PutPlannedPaymentDto plannedPaymentDto);
        public Task<bool?> DeletePaymentBaseWithAssignmentAsync(
            Guid guid,
            bool isPlanned);
        public Task<bool?> PatchPaymentBaseStatusAsync(
            Guid guid,
            PaymentStatusDto paymentDto,
            bool isPlanned);
    }
}
