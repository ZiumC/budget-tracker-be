using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices.PaymentService
{
    public class PaymentDbService : IPaymentDbService
    {
        private readonly MainDbContext _mainDbContext;
        private readonly string _orderByDesc = "desc";

        public PaymentDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }

        public async Task<IEnumerable<Payment>?> GetBudgetPaymentsAsync(
            Guid guid, 
            int page, 
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy)
        {
            var getBudgetPaymentsQuery = _mainDbContext.Payment
                .Where(p => p.IdBudget == guid)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                getBudgetPaymentsQuery = getBudgetPaymentsQuery
                    .Where(p => p.DateUpdated >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                getBudgetPaymentsQuery = getBudgetPaymentsQuery
                    .Where(p => p.DateUpdated <= toDate.Value);
            }

            getBudgetPaymentsQuery = getBudgetPaymentsQuery
                .OrderBy(p => p.DateUpdated);

            if (!string.IsNullOrEmpty(orderBy) &&
               orderBy.ToLower().Equals(_orderByDesc))
            {
                getBudgetPaymentsQuery = getBudgetPaymentsQuery
                .OrderByDescending(p => p.DateUpdated);
            }

            //var getBudgetPaymentsQuery = _mainDbContext.Payment
            //    .Where(p => p.IdBudget == guid)
            //    .OrderBy(p => p.DateUpdated)
            //    .Skip((page - 1) * pageSize)
            //    .Take(pageSize)
            //    .ToListAsync();

            return await getBudgetPaymentsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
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
