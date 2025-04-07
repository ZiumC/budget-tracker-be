using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BudgetTracker.Services.DatabaseServices
{
    public class BudgetDbService : IBudgetDbService
    {
        private readonly MainDbContext _mainDbContext;
        private readonly Dictionary<string, Expression<Func<Budget, object>>> _orderBudgetSelectors;

        public BudgetDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
            _orderBudgetSelectors = new Dictionary<string, Expression<Func<Budget, object>>>
             {
                 { DbServiceConfig.DateStart.ToLower(), b => b.DateStart },
             };
        }

        private IQueryable<Budget> GetBudgetsQuery(
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order)
        {
            var getBudgetsQuery = _mainDbContext.Budget
                    .AsQueryable();

            if (fromDate.HasValue)
            {
                getBudgetsQuery = getBudgetsQuery
                    .Where(b => b.DateStart.Date >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                getBudgetsQuery = getBudgetsQuery
                    .Where(b => b.DateStart.Date <= toDate.Value.Date);
            }

            if (!string.IsNullOrEmpty(orderBy))
            {
                bool isDescOrder = true;
                if (!string.IsNullOrEmpty(order) && !order.ToLower().Equals(DbServiceConfig.Order))
                {
                    isDescOrder = false;
                }

                if (_orderBudgetSelectors.TryGetValue(orderBy.ToLower(), out var orderSelector))
                {
                    getBudgetsQuery = isDescOrder ?
                        getBudgetsQuery.OrderByDescending(orderSelector) :
                        getBudgetsQuery.OrderBy(orderSelector);
                }
            }
            else
            {
                getBudgetsQuery = getBudgetsQuery
                    .OrderBy(b => b.DateStart);
            }

            return getBudgetsQuery;
        }

        public async Task<Budget?> GetBudgetEntityAsync(Guid guid)
        {
            var getBudgetQuery = _mainDbContext.Budget
                .Where(b => b.Id == guid)
                .FirstOrDefaultAsync();

            return await getBudgetQuery;
        }

        public async Task<IEnumerable<Budget>?> GetBudgetEntitiesAsync(
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order)
        {
            return await GetBudgetsQuery(fromDate, toDate, orderBy, order)
                .ToListAsync();
        }
        public async Task<IEnumerable<Budget>?> GetBudgetEntitiesAsync(
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order)
        {
            return await GetBudgetsQuery(fromDate, toDate, orderBy, order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Guid> CreateBudgetEntityAsync(Budget newBudget)
        {
            _mainDbContext.Budget.Add(newBudget);
            await _mainDbContext.SaveChangesAsync();
            return newBudget.Id;
        }

        public async Task<bool> UpdateBudgetEntityDataAsync(Budget budget)
        {
            _mainDbContext.Budget.Update(budget);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteBudgetEntityAsync(Budget budget)
        {
            using var transaction = await _mainDbContext.Database.BeginTransactionAsync();
            Guid budgetId = budget.Id;
            try
            {
                var budgetEntity = await _mainDbContext.Budget
                    .Where(b => b.Id == budgetId)
                    .FirstOrDefaultAsync();

                var paymentEntities = await _mainDbContext.Payments
                    .Where(p => p.IdBudget == budgetId)
                    .ToListAsync();

                var incomeEntities = await _mainDbContext.Income
                    .Where(i => i.IdBudget == budgetId)
                    .ToListAsync();

                _mainDbContext.Income.RemoveRange(incomeEntities);
                _mainDbContext.Payments.RemoveRange(paymentEntities);
                _mainDbContext.Budget.Remove(budget);
                await _mainDbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<int> GetBudgetsCountAsync()
        {
            return await _mainDbContext.Budget.CountAsync();
        }
    }
}
