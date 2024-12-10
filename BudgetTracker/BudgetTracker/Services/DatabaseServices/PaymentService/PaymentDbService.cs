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

        public async Task<IEnumerable<Payment>?> GetBudgetPaymentsAsync(Guid guid, int page, int pageSize)
        {
            var getBudgetPaymentsQuery = _mainDbContext.Payment
                .Where(p => p.IdBudget == guid)
                .OrderBy(p => p.DateUpdated)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return await getBudgetPaymentsQuery;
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
