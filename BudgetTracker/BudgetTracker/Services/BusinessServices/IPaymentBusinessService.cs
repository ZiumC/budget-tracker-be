using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.BusinessServices
{
    public interface IPaymentBusinessService
    {
        public Task<GetPaymentDto?> GetPaymentAsync(Guid guid);
        public Task<bool?> UpdatePaymentAsync(
            Guid guid,
            PutPaymentDto paymentDto);
        public Task<bool?> UpdatePlannedPaymentAsync(
            Guid guid,
            PutPlannedPaymentDto plannedPaymentDto);
        public Task<bool?> DeletePaymentAsync(Guid guid);
        public Task<bool?> DeletePlannedPaymentAsync(Guid guid);
        public Task<bool?> PatchPaymentsStatusAsync(
            Guid guid,
            PaymentStatusDto paymentDto,
            bool isPlanned);
        public Task<bool?> PatchPlannedPaymentAsync(
            Guid guid,
            PaymentStatusDto paymentDto);
    }
}
