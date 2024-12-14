using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices.BudgetService
{
    public class BudgetDbService : IBudgetDbService
    {
        private readonly MainDbContext _mainDbContext;
        private readonly string _orderByDesc = "desc";

        public BudgetDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }

        public async Task<Budget?> GetBudgetAsync(Guid guid)
        {
            var getBudgetQuery = _mainDbContext.Budget
                .Where(b => b.Id == guid)
                .FirstOrDefaultAsync();

            return await getBudgetQuery;
        }

        public async Task<IEnumerable<Budget>?> GetBudgetsAsync(
            int page,
            int pageSize,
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

            return await getBudgetsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
