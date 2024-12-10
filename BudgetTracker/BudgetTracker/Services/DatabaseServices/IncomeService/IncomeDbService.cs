using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices.IncomeService
{
    public class IncomeDbService : IIncomeDbService
    {
        private readonly MainDbContext _mainDbContext;

        public IncomeDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }

        public async Task<IEnumerable<Income>?> GetBudgetIncomesAsync(Guid guid, int page, int pageSize)
        {
            var getBudgetIncomesQuery = _mainDbContext.Income
                .Where(i => i.IdBudget == guid)
                .OrderBy(i => i.DateUpdated)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return await getBudgetIncomesQuery;
        }

        public async Task<Income?> GetIncomeAsync(Guid guid)
        {
            var getPaymentQuery = _mainDbContext.Income
                .Where(p => p.Id == guid)
                .FirstOrDefaultAsync();

            return await getPaymentQuery;
        }
    }
}
