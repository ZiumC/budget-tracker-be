using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices
{
    public class BudgetDbService : IBudgetDbService
    {
        private readonly MainDbContext _mainDbContext;
        private readonly string _orderByDesc = DbServiceConfig.OrderByDesc;

        public BudgetDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }

        private IQueryable<Budget> GetBudgetsQuery(
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy)
        {
            var getBudgetsQuery = _mainDbContext.Budget
                    .AsQueryable();

            if (fromDate.HasValue)
            {
                getBudgetsQuery = getBudgetsQuery
                    .Where(b => b.DateStart >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                getBudgetsQuery = getBudgetsQuery
                    .Where(b => b.DateStart <= toDate.Value);
            }

            getBudgetsQuery = getBudgetsQuery
            .OrderBy(b => b.DateStart);

            if (!string.IsNullOrEmpty(orderBy) &&
                orderBy.ToLower().Equals(_orderByDesc))
            {
                getBudgetsQuery = getBudgetsQuery
                .OrderByDescending(b => b.DateStart);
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
            string? orderBy)
        {
            return await GetBudgetsQuery(fromDate, toDate, orderBy)
                .ToListAsync();
        }
        public async Task<IEnumerable<Budget>?> GetBudgetEntitiesAsync(
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy)
        {
            return await GetBudgetsQuery(fromDate, toDate, orderBy)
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

                var paymentEntities = await _mainDbContext.Payment
                    .Where(p => p.IdBudget == budgetId)
                    .ToListAsync();

                var incomeEntities = await _mainDbContext.Income
                    .Where(i => i.IdBudget == budgetId)
                    .ToListAsync();

                _mainDbContext.Income.RemoveRange(incomeEntities);
                _mainDbContext.Payment.RemoveRange(paymentEntities);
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

        public async Task<int> GetBudgetPaymentsCountAsync(
            Guid guid,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var getBudgetPaymentsQuery = _mainDbContext.Payment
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
