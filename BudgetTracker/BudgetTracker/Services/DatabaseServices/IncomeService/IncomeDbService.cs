using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices.IncomeService
{
    public class IncomeDbService : IIncomeDbService
    {
        private readonly MainDbContext _mainDbContext;
        private readonly string _orderByDesc = "desc";

        public IncomeDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }

        public async Task<IEnumerable<Income>?> GetBudgetIncomesAsync(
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

        public async Task<Income?> GetIncomeAsync(Guid guid)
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

        public async Task<bool> UpdateIncomeDataAsync(Guid guid, Income newIncome)
        {
            var oldIncome = await _mainDbContext.Income
                .Where(i => i.Id == guid)
                .FirstOrDefaultAsync();

            if (oldIncome == null)
            {
                return false;
            }

            oldIncome.Name = newIncome.Name;
            oldIncome.IsSurplus = newIncome.IsSurplus;
            oldIncome.Wage = newIncome.Wage;
            oldIncome.DateUpdated = DateTime.Now;

            await _mainDbContext.SaveChangesAsync();
            return true;
        }
    }
}
