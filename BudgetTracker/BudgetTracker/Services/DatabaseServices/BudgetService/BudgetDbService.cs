using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices.BudgetService
{
    public class BudgetDbService : IBudgetDbService
    {
        private readonly MainDbContext _mainDbContext;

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

        public async Task<IEnumerable<Budget>?> GetBudgetsAsync(int page, int pageSize)
        {
            var getBudgetsQuery = _mainDbContext.Budget
                .OrderBy(b => b.DateStart)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return await getBudgetsQuery;
        }
    }
}
