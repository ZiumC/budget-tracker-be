using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IPaymentAppService
    {
        public Task<ServiceStatus<GetReguralPaymentDto>> GetRegularPaymentAsync(
            Guid guid);
        public Task<ServiceStatus<GetPaymentAssignmentDto>> GetPaymentBaseAssignmentAsync(
            Guid guid,
            bool isPlanned);
        public Task<ServiceStatus<bool>> UpdateRegularPaymentAsync(
            Guid guid,
            PutReguralPaymentDto paymentDto);
        public Task<ServiceStatus<bool>> UpdatePlannedPaymentAsync(
            Guid guid,
            PutPlannedPaymentDto plannedPaymentDto);
        public Task<ServiceStatus<bool>> DeletePaymentBaseWithAssignmentAsync(
            Guid guid,
            bool isPlanned);
        public Task<ServiceStatus<bool>> PatchPaymentBaseStatusAsync(
            Guid guid,
            PaymentStatusDto paymentDto,
            bool isPlanned);
    }
}
