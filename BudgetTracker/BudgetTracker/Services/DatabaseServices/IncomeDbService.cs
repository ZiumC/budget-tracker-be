using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices
{
    public class IncomeDbService : IIncomeDbService
    {
        private readonly MainDbContext _mainDbContext;
        private readonly string _orderByDesc = "desc";

        public IncomeDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }

        public async Task<IEnumerable<Income>?> GetBudgetIncomeEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy)
        {
            var getBudgetIncomesQuery = _mainDbContext.Income
                .Where(i => i.IdBudget == guid)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                getBudgetIncomesQuery = getBudgetIncomesQuery
                    .Where(i => i.DateUpdated >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                getBudgetIncomesQuery = getBudgetIncomesQuery
                    .Where(i => i.DateUpdated <= toDate.Value);
            }

            getBudgetIncomesQuery = getBudgetIncomesQuery
                .OrderBy(i => i.DateUpdated);

            if (!string.IsNullOrEmpty(orderBy) &&
                orderBy.ToLower().Equals(_orderByDesc))
            {
                getBudgetIncomesQuery = getBudgetIncomesQuery
                .OrderByDescending(i => i.DateUpdated);
            }

            return await getBudgetIncomesQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Income?> GetIncomeEntityAsync(Guid guid)
        {
            var getPaymentQuery = _mainDbContext.Income
                .Where(p => p.Id == guid)
                .FirstOrDefaultAsync();

            return await getPaymentQuery;
        }

        public async Task<Guid?> CreateBudgetIncomeAsync(Income income)
        {
            _mainDbContext.Income.Add(income);
            await _mainDbContext.SaveChangesAsync();
            return income.Id;
        }

        public async Task<bool> UpdateIncomeDataAsync(Income newIncome)
        {
            _mainDbContext.Income.Update(newIncome);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }
    }
}
