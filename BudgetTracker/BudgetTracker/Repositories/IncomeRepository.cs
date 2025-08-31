using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels.Income;
using BudgetTracker.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BudgetTracker.Repositories
{
    public class IncomeRepository : IIncomeRepository
    {
        private readonly MainDbContext _mainDbContext;
        private readonly Dictionary<string, Expression<Func<IncomeModel, object>>> _orderIncomeSelectors;

        public IncomeRepository(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
            _orderIncomeSelectors = new Dictionary<string, Expression<Func<IncomeModel, object>>>
             {
                 { DbOrderTypes.DateUpdated.ToLower(), i => i.DateUpdated },
                 { DbOrderTypes.Wage.ToLower(), i => i.Wage },
                 { DbOrderTypes.SurplusFirst.ToLower(), i => i.IsSurplus }
             };
        }

        public async Task<IEnumerable<IncomeModel>?> GetBudgetIncomeEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var getBudgetIncomesQuery = _mainDbContext.Income
                .Where(i => i.IdBudget == guid)
                .AsQueryable();

            if (!string.IsNullOrEmpty(orderBy))
            {
                bool isDescOrder = true;
                if (!string.IsNullOrEmpty(order) && !order.ToLower().Equals(DbOrderTypes.Order))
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

            return await getBudgetIncomesQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Dictionary<IncomeModel, IncomeCategoryAssignmentModel?>> GetBudgetIncomeWithAssignmentEntitiesAsync(
            Guid guid)
        {

            var query = await _mainDbContext.Income
                .Where(i => i.IdBudget == guid)
                .GroupJoin(
                    _mainDbContext.IncomeCategoryAssignments,
                    right => right.Id,
                    left => left.IdIncome,
                    (right, matches) => new { right, matches }
                )
                .SelectMany(
                    x => x.matches.DefaultIfEmpty(),
                    (x, match) => new
                    {
                        Income = x.right,
                        IncomeAssignment = match
                    }
                ).ToListAsync();

            var result = new Dictionary<IncomeModel, IncomeCategoryAssignmentModel?>();

            foreach (var queryResult in query)
            {
                result.Add(queryResult.Income, queryResult.IncomeAssignment);
            }

            return result;
        }

        public async Task<IncomeModel?> GetIncomeEntityAsync(Guid guid)
        {
            var getPaymentQuery = _mainDbContext.Income
                .Where(p => p.Id == guid)
                .FirstOrDefaultAsync();

            return await getPaymentQuery;
        }

        public async Task<Guid?> CreateBudgetIncomeEntityAsync(
            IncomeModel newIncome,
            Guid idIncomeCategory,
            string? assignmentComment)
        {
            await using var transaction = await _mainDbContext.Database.BeginTransactionAsync();

            try
            {
                var incomeCategoryEntity = await _mainDbContext.Categories
                    .OfType<IncomeCategoryModel>()
                    .Where(c => c.Id == idIncomeCategory)
                    .FirstOrDefaultAsync();

                if (incomeCategoryEntity == null)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                _mainDbContext.Income.Add(newIncome);
                await _mainDbContext.SaveChangesAsync();

                var categoryAssignment = new IncomeCategoryAssignmentModel
                {
                    DateUpdated = DateTime.Now,
                    Comment = assignmentComment,
                    IdCategory = idIncomeCategory,
                    IdIncome = newIncome.Id
                };

                _mainDbContext.IncomeCategoryAssignments.Add(categoryAssignment);
                await _mainDbContext.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                return null;
            }

            return newIncome.Id;
        }

        public async Task<bool> UpdateIncomeEntityDataAsync(
            IncomeModel incomeData,
            IncomeCategoryAssignmentModel? incomeCategoryAssignmentData)
        {
            await using var transaction = await _mainDbContext.Database.BeginTransactionAsync();

            try
            {
                if (incomeCategoryAssignmentData != null)
                {
                    _mainDbContext.IncomeCategoryAssignments.Update(incomeCategoryAssignmentData);
                    await _mainDbContext.SaveChangesAsync();
                }

                _mainDbContext.Income.Update(incomeData);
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

        public async Task<bool> DeleteIncomeEntityAsync(
            IncomeModel income,
            IncomeCategoryAssignmentModel? categoryAssignment)
        {
            await using var transaction = await _mainDbContext.Database.BeginTransactionAsync();

            try
            {
                if (categoryAssignment != null)
                {
                    _mainDbContext.IncomeCategoryAssignments.Remove(categoryAssignment);
                    await _mainDbContext.SaveChangesAsync();
                }

                _mainDbContext.Remove(income);
                await _mainDbContext.SaveChangesAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }

            await transaction.CommitAsync();
            return true;
        }

        public async Task<IncomeCategoryAssignmentModel?> GetIncomeAssignmentEntityAsync(Guid guid)
        {
            return await _mainDbContext.IncomeCategoryAssignments
                .Where(ica => ica.IdIncome == guid)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> CreateIncomeAssignmentAsync(IncomeCategoryAssignmentModel incomeAssignment)
        {
            _mainDbContext.IncomeCategoryAssignments.Add(incomeAssignment);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<Dictionary<IncomeModel, IncomeCategoryAssignmentModel?>> GetIncomeWithAssignmentEntitiesInRangeAsync(
            DateTime fromDate,
            DateTime toDate)
        {
            var query = await _mainDbContext.Budget
                .Where(b => b.DateStart >= fromDate && b.DateStart <= toDate)
                .Join(_mainDbContext.Income,
                    budget => budget.Id,
                    income => income.IdBudget,
                    (budget, income) => new { budget, income })
                .Select(x => x.income)
                .GroupJoin(_mainDbContext.IncomeCategoryAssignments,
                    income => income.Id,
                    incomeCategory => incomeCategory.IdIncome,
                    (income, incomeCategory) => new { income, incomeCategory })
                .SelectMany(
                    x => x.incomeCategory.DefaultIfEmpty(),
                    (x, match) => new
                    {
                        Income = x.income,
                        IncomeAssignment = match
                    }
                ).ToListAsync();

            var result = new Dictionary<IncomeModel, IncomeCategoryAssignmentModel?>();

            foreach (var queryResult in query)
            {
                result.Add(queryResult.Income, queryResult.IncomeAssignment);
            }

            return result;
        }

        public async Task<IEnumerable<IncomeModel>> GetBudgetIncomesAsync(Guid guid)
        {
            return await _mainDbContext.Income
                .Where(i => i.IdBudget == guid)
                .ToListAsync();
        }

        public async Task<IEnumerable<IncomeModel>> GetIncomesWithSavingsInBudgetAsync(Guid guid)
        {
            return await _mainDbContext.Income
                .Where(i => i.IdBudget == guid && i.Savings > 0)
                .ToListAsync();
        }

        public async Task<IEnumerable<IncomeModel>> GetIncomesWithSavingsInRangeAsync(
            DateTime fromDate,
            DateTime toDate)
        {

            return await _mainDbContext.Budget
                .Where(
                    budget => budget.DateStart >= fromDate &&
                    budget.DateStart <= toDate)
                .Join(
                    _mainDbContext.Income,
                    budget => budget.Id,
                    income => income.IdBudget,
                    (budget, income) => income)
                .Where(x => x.Savings > 0)
                .ToListAsync();
        }
    }
}
