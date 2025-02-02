using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BudgetTracker.Services.DatabaseServices
{
    public class IncomeDbService : IIncomeDbService
    {
        private readonly MainDbContext _mainDbContext;
        private readonly Dictionary<string, Expression<Func<Income, object>>> _orderIncomeSelectors;

        public IncomeDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
            _orderIncomeSelectors = new Dictionary<string, Expression<Func<Income, object>>>
             {
                 { DbServiceConfig.DateUpdated.ToLower(), p => p.DateUpdated },
                 { DbServiceConfig.Wage.ToLower(), p => p.Wage },
                 { DbServiceConfig.SurplusFirst.ToLower(), p => p.IsSurplus }
             };
        }

        public async Task<IEnumerable<Income>?> GetBudgetIncomeEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order)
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

            if (!string.IsNullOrEmpty(orderBy))
            {
                bool isDescOrder = true;
                if (!string.IsNullOrEmpty(order) && !order.ToLower().Equals(DbServiceConfig.Order))
                {
                    isDescOrder = false;
                }

                if (_orderIncomeSelectors.TryGetValue(orderBy.ToLower(), out var orderSelector))
                {
                    getBudgetIncomesQuery = isDescOrder ?
                        getBudgetIncomesQuery.OrderByDescending(orderSelector) :
                        getBudgetIncomesQuery.OrderBy(orderSelector);
                }
            }
            else
            {
                getBudgetIncomesQuery = getBudgetIncomesQuery
                    .OrderByDescending(p => p.DateUpdated);
            }

            //getBudgetIncomesQuery = getBudgetIncomesQuery
            //    .OrderBy(i => i.DateUpdated);

            //if (!string.IsNullOrEmpty(orderBy) &&
            //    orderBy.ToLower().Equals(_orderByDesc))
            //{
            //    getBudgetIncomesQuery = getBudgetIncomesQuery
            //    .OrderByDescending(i => i.DateUpdated);
            //}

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

            return await getBudgetIncomesQuery.CountAsync();
        }
    }
}
