using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels.Payment;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices
{
    public class PaginationDbService : IPaginationDbService
    {
        private readonly MainDbContext _mainDbContext;

        public PaginationDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }

        public async Task<int> GetBudgetIncomesCountAsync(
            Guid guid,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var getBudgetIncomesQuery = _mainDbContext.Income
                .Where(p => p.IdBudget == guid)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                getBudgetIncomesQuery = getBudgetIncomesQuery
                    .Where(p => p.DateUpdated.Date >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                getBudgetIncomesQuery = getBudgetIncomesQuery
                    .Where(p => p.DateUpdated.Date <= toDate.Value.Date);
            }

            var test = await getBudgetIncomesQuery.ToListAsync();
            Console.WriteLine(test);

            return await getBudgetIncomesQuery.CountAsync();
        }

        public async Task<int> GetBudgetPaymentsCountAsync(
            Guid guid,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var getBudgetPaymentsQuery = _mainDbContext.Payments
                .OfType<PaymentModel>()
                .Where(p => p.IdBudget == guid)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                getBudgetPaymentsQuery = getBudgetPaymentsQuery
                    .Where(p => p.DateUpdated.Date >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                getBudgetPaymentsQuery = getBudgetPaymentsQuery
                    .Where(p => p.DateUpdated.Date <= toDate.Value.Date);
            }

            return await getBudgetPaymentsQuery.CountAsync();
        }

        public async Task<int> GetBudgetPlannedPaymentsCountAsync(
            Guid guid,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var getBudgetPaymentsQuery = _mainDbContext.Payments
                .OfType<PlannedPayment>()
                .Where(p => p.IdBudget == guid)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                getBudgetPaymentsQuery = getBudgetPaymentsQuery
                    .Where(p => p.DateUpdated.Date >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                getBudgetPaymentsQuery = getBudgetPaymentsQuery
                    .Where(p => p.DateUpdated.Date <= toDate.Value.Date);
            }

            return await getBudgetPaymentsQuery.CountAsync();
        }
    }
}
