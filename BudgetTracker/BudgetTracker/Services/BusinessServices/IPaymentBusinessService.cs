using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.BusinessServices
{
    public interface IPaymentBusinessService
    {
        public Task<GetPaymentDto?> GetPaymentAsync(Guid guid);
        public Task<bool?> UpdatePaymentAsync(
            Guid guid,
            PutPaymentDto paymentDto);
        public Task<bool?> DeletePaymentAsync(Guid guid);
    }
}
