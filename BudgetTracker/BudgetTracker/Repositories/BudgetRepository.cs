using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BudgetTracker.Repositories
{
    public class BudgetRepository : IBudgetRepository
    {
        private readonly MainDbContext _mainDbContext;
        private readonly Dictionary<string, Expression<Func<BudgetModel, object>>> _orderBudgetSelectors;

        public BudgetRepository(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
            _orderBudgetSelectors = new Dictionary<string, Expression<Func<BudgetModel, object>>>
             {
                 { DbOrderTypes.DateStart.ToLower(), b => b.DateStart },
             };
        }

        private IQueryable<BudgetModel> GetBudgetsQuery(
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
                if (!string.IsNullOrEmpty(order) && !order.ToLower().Equals(DbOrderTypes.Order))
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

        public async Task<BudgetModel?> GetBudgetEntityAsync(Guid guid)
        {
            var getBudgetQuery = _mainDbContext.Budget
                .Where(b => b.Id == guid)
                .FirstOrDefaultAsync();

            return await getBudgetQuery;
        }

        public async Task<IEnumerable<BudgetModel>?> GetBudgetEntitiesAsync(
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order)
        {
            return await GetBudgetsQuery(fromDate, toDate, orderBy, order)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<IEnumerable<BudgetModel>?> GetBudgetEntitiesAsync(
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
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Guid> CreateBudgetEntityAsync(BudgetModel newBudget)
        {
            _mainDbContext.Budget.Add(newBudget);
            await _mainDbContext.SaveChangesAsync();
            return newBudget.Id;
        }

        public async Task<bool> UpdateBudgetEntityDataAsync(BudgetModel budget)
        {
            _mainDbContext.Budget.Update(budget);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteBudgetEntityAsync(BudgetModel budget)
        {
            using var transaction = await _mainDbContext.Database.BeginTransactionAsync();
            try
            {
                //Remove regural payments
                var reguralPaymentEntities = await _mainDbContext.Payment
                    .Where(p => p.IdBudget == budget.Id && p is RegularPaymentModel)
                    .ToListAsync();

                var reguralPaymentAssignmentEntities = reguralPaymentEntities
                    .Join(
                        _mainDbContext.PaymentCategoryAssignments,
                        payments => payments.Id,
                        assignments => assignments.IdPayment,
                        (payments, assignments) => assignments);

                _mainDbContext.PaymentCategoryAssignments
                    .RemoveRange(reguralPaymentAssignmentEntities);
                _mainDbContext.Payment
                    .RemoveRange(reguralPaymentEntities);

                //Remove planned payments
                var plannedPaymentEntities = await _mainDbContext.Payment
                    .Where(p => p.IdBudget == budget.Id && p is PlannedPaymentModel)
                    .ToListAsync();

                var plannedPaymentAssignmentEntities = plannedPaymentEntities
                    .Join(
                        _mainDbContext.PaymentCategoryAssignments,
                        payments => payments.Id,
                        assignments => assignments.IdPayment,
                        (payments, assignments) => assignments);

                _mainDbContext.PaymentCategoryAssignments
                    .RemoveRange(plannedPaymentAssignmentEntities);
                _mainDbContext.Payment
                    .RemoveRange(plannedPaymentEntities);

                //Remove incomes
                var incomeEntities = await _mainDbContext.Income
                    .Where(i => i.IdBudget == budget.Id)
                    .ToListAsync();

                var incomeAssignmentEntities = incomeEntities
                    .Join(
                    _mainDbContext.IncomeCategoryAssignments,
                    incomes => incomes.Id,
                    assignments => assignments.IdIncome,
                    (incomes, assignments) => assignments);

                _mainDbContext.IncomeCategoryAssignments
                    .RemoveRange(incomeAssignmentEntities);
                _mainDbContext.Income
                    .RemoveRange(incomeEntities);

                //Remove budget
                var budgetEntity = await _mainDbContext.Budget
                    .Where(b => b.Id == budget.Id)
                    .FirstOrDefaultAsync();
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
            return await _mainDbContext.Budget
                .AsNoTracking()
                .CountAsync();
        }

        public async Task<IEnumerable<BudgetModel>> GetBudgetEntitiesAsync(
            DateTime fromDate,
            DateTime toDate)
        {
            var budgetsList = GetBudgetsQuery(fromDate, toDate, null, null)
                .AsNoTracking()
                .ToListAsync();

            var budgetIds = budgetsList.Result.Select(x => x.Id).ToList();

            var incomes = await _mainDbContext.Income
                .Where(i => budgetIds.Contains(i.IdBudget))
                .AsNoTracking()
                .ToListAsync();

            var payments = await _mainDbContext.Payment
                .Where(p => budgetIds.Contains(p.IdBudget))
                .AsNoTracking()
                .ToListAsync();

            var incomesLookup = incomes.ToLookup(i => i.IdBudget);
            var paymentsLookup = payments.ToLookup(p => p.IdBudget);

            return budgetsList.Result.Select(bl => new BudgetModel
            {
                Id = bl.Id,
                Name = bl.Name,
                DateStart = bl.DateStart,
                DateEnd = bl.DateEnd,
                Incomes = incomesLookup[bl.Id].ToList(),
                Payments = paymentsLookup[bl.Id].ToList(),
            });
        }
    }
}
