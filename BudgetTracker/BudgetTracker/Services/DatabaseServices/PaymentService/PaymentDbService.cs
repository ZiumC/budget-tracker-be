using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices.PaymentService
{
    public class PaymentDbService : IPaymentDbService
    {
        private readonly MainDbContext _mainDbContext;

        public PaymentDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }

        public async Task<Payment?> GetPaymentAsync(Guid guid)
        {
            var getPaymentQuery = _mainDbContext.Payment
                .Where(p => p.Id == guid)
                .FirstOrDefaultAsync();

            return await getPaymentQuery;
        }
    }
}
