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

        public async Task<IncomeModel?> GetIncomeEntityAsync(Guid guid)
        {
            var getPaymentQuery = _mainDbContext.Income
                .Where(p => p.Id == guid)
                .FirstOrDefaultAsync();

            return await getPaymentQuery;
        }

        public async Task<Guid> CreateBudgetIncomeEntityAsync(IncomeModel newIncome)
        {
            _mainDbContext.Income.Add(newIncome);
            await _mainDbContext.SaveChangesAsync();
            return newIncome.Id;
        }

        public async Task<bool> UpdateIncomeEntityDataAsync(IncomeModel income)
        {
            _mainDbContext.Income.Update(income);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteIncomeEntityAsync(IncomeModel income)
        {
            _mainDbContext.Remove(income);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IncomeCategoryAssignmentModel?> GetIncomeAssignmentEntityAsync(Guid guid)
        {
            return await _mainDbContext.IncomeCategoryAssignments
                .Where(ica => ica.IdIncome == guid)
                .FirstOrDefaultAsync();
        }
    }
}
