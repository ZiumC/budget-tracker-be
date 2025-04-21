using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.DatabaseModels.Payment;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BudgetTracker.Services.DatabaseServices
{
    public class CategoryDbService : ICategoryDbService
    {
        private readonly MainDbContext _mainDbContext;
        private readonly Dictionary<string, Expression<Func<PaymentCategory, object>>> _orderPaymentCategorySelectors;

        public CategoryDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
            _orderPaymentCategorySelectors = new Dictionary<string, Expression<Func<PaymentCategory, object>>>
             {
                 { DbOrderTypes.DateUpdated.ToLower(), i => i.DateUpdated },
                 { DbOrderTypes.Name.ToLower(), i => i.Name }
            };
        }

        private IQueryable<PaymentCategory> GetOrderedCategoriesQuery(
            IQueryable<PaymentCategory> paymentCategoryQuery,
            string? orderBy,
            string? order)
        {
            if (!string.IsNullOrEmpty(orderBy))
            {
                bool isDescOrder = true;
                if (!string.IsNullOrEmpty(order) && !order.ToLower().Equals(DbOrderTypes.Order))
                {
                    isDescOrder = false;
                }

                if (_orderPaymentCategorySelectors.TryGetValue(orderBy.ToLower(), out var orderSelector))
                {
                    paymentCategoryQuery = isDescOrder ?
                        paymentCategoryQuery.OrderByDescending(orderSelector) :
                        paymentCategoryQuery.OrderBy(orderSelector);
                }
            }
            else
            {
                paymentCategoryQuery = paymentCategoryQuery
                    .OrderByDescending(p => p.DateUpdated);
            }

            return paymentCategoryQuery;
        }

        public async Task<PaymentCategoryAssignment> GetPaymentAssignmentEntityAsync(
            Guid id)
        {
            return await _mainDbContext.PaymentCategoryAssignments
                .Where(pca => pca.Id == id)
                .FirstAsync();
        }

        public async Task<PaymentCategory?> GetPaymentCategoryEntityAsync(Guid id)
        {
            return await _mainDbContext.Categories
                .OfType<PaymentCategory>()
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<PaymentCategory>?> GetNeedsCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var needsCategoriesQuery = _mainDbContext.Categories
                .OfType<PaymentCategory>()
                .Where(pc => pc.IsNeeds)
                .AsQueryable();

            return await GetOrderedCategoriesQuery(
                    needsCategoriesQuery,
                    orderBy,
                    order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<PaymentCategory>?> GetWantsCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var wantsCategoriesQuery = _mainDbContext.Categories
                .OfType<PaymentCategory>()
                .Where(pc => pc.IsWants)
                .AsQueryable();

            return await GetOrderedCategoriesQuery(
                    wantsCategoriesQuery,
                    orderBy,
                    order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<PaymentCategory>?> GetSavingCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var savingsCategoriesQuery = _mainDbContext.Categories
                .OfType<PaymentCategory>()
                .Where(pc => pc.IsSavings)
                .AsQueryable();

            return await GetOrderedCategoriesQuery(
                    savingsCategoriesQuery,
                    orderBy,
                    order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Guid> CreateCategoryBaseEntityAsync(CategoryBase newCategoryBase)
        {
            _mainDbContext.Categories.Add(newCategoryBase);
            await _mainDbContext.SaveChangesAsync();
            return newCategoryBase.Id;
        }

        public async Task<bool> UpdateCategoryBaseEntityDataAsync(CategoryBase categoryBase)
        {
            _mainDbContext.Categories.Update(categoryBase);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }
    }
}
