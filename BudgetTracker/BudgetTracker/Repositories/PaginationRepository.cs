using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels.MainDb.Income;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Repositories
{
    public class PaginationRepository : IPaginationRepository
    {
        private readonly MainDbContext _mainDbContext;

        public PaginationRepository(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }

        public async Task<int> GetBudgetIncomesCountAsync(
            Guid guid,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var getBudgetIncomesQuery = _mainDbContext.Income
                .Where(p => p.IdBudget == guid)
                .AsNoTracking()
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

        public async Task<int> GetBudgetPaymentsCountAsync(
            Guid guid,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var getBudgetPaymentsQuery = _mainDbContext.Payment
                .OfType<RegularPaymentModel>()
                .Where(p => p.IdBudget == guid)
                .AsNoTracking()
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

        public async Task<int> GetBudgetPlannedPaymentsCountAsync(
            Guid guid,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var getBudgetPaymentsQuery = _mainDbContext.Payment
                .OfType<PlannedPaymentModel>()
                .Where(p => p.IdBudget == guid)
                .AsNoTracking()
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

        public async Task<int> GetNeedsCategoriesCountAsync()
        {
            return await _mainDbContext.Category
                .OfType<PaymentCategoryModel>()
                .Where(c => c.IsNeeds)
                .AsNoTracking()
                .CountAsync();
        }

        public async Task<int> GetWantsCategoriesCountAsync()
        {
            return await _mainDbContext.Category
                .OfType<PaymentCategoryModel>()
                .Where(c => c.IsWants)
                .AsNoTracking()
                .CountAsync();
        }

        public async Task<int> GetSavingsCategoriesCountAsync()
        {
            return await _mainDbContext.Category
                .OfType<PaymentCategoryModel>()
                .Where(c => c.IsSavings)
                .AsNoTracking()
                .CountAsync();
        }

        public async Task<int> GetIncomeCategoriesCountAsync()
        {
            return await _mainDbContext.Category
                .OfType<IncomeCategoryModel>()
                .AsNoTracking()
                .CountAsync();
        }
    }
}
