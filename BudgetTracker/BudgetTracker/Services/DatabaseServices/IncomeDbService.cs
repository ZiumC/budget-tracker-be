using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices
{
    public class IncomeDbService : IIncomeDbService
    {
        private readonly MainDbContext _mainDbContext;
        private readonly string _orderByDesc = DbServiceConfig.OrderByDesc;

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
                    .Where(i => i.DateUpdated.Date >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                getBudgetIncomesQuery = getBudgetIncomesQuery
                    .Where(i => i.DateUpdated.Date <= toDate.Value.Date);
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

        public async Task<Guid?> CreateBudgetIncomeEntityAsync(Income newIncome)
        {
            _mainDbContext.Income.Add(newIncome);
            await _mainDbContext.SaveChangesAsync();
            return newIncome.Id;
        }

        public async Task<bool> UpdateIncomeEntityDataAsync(Income income)
        {
            _mainDbContext.Income.Update(income);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteIncomeEntityAsync(Income income)
        {
            _mainDbContext.Remove(income);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetBudgetPaymentsCountAsync(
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

            return await getBudgetIncomesQuery.CountAsync();
        }
    }
}
