using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.DatabaseModels.Income;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BudgetTracker.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly MainDbContext _mainDbContext;
        private readonly Dictionary<string, Expression<Func<PaymentCategoryModel, object>>> _orderPaymentCategorySelectors;

        public CategoryRepository(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
            _orderPaymentCategorySelectors = new Dictionary<string, Expression<Func<PaymentCategoryModel, object>>>
             {
                 { DbOrderTypes.DateUpdated.ToLower(), i => i.DateUpdated },
                 { DbOrderTypes.Name.ToLower(), i => i.Name }
            };
        }

        private IQueryable<PaymentCategoryModel> GetOrderedPaymentCategoriesQuery(
            IQueryable<PaymentCategoryModel> paymentCategoryQuery,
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

        public async Task<PaymentCategoryAssignmentModel?> GetPaymentAssignmentEntityAsync(
            Guid id)
        {
            return await _mainDbContext.PaymentCategoryAssignments
                .Where(pca => pca.IdPayment == id)
                .FirstOrDefaultAsync();
        }

        public async Task<PaymentCategoryModel?> GetPaymentCategoryEntityAsync(Guid id)
        {
            return await _mainDbContext.Categories
                .OfType<PaymentCategoryModel>()
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<PaymentCategoryModel>?> GetNeedsCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var needsCategoriesQuery = _mainDbContext.Categories
                .OfType<PaymentCategoryModel>()
                .Where(pc => pc.IsNeeds)
                .AsQueryable();

            return await GetOrderedPaymentCategoriesQuery(
                    needsCategoriesQuery,
                    orderBy,
                    order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<PaymentCategoryModel>?> GetWantsCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var wantsCategoriesQuery = _mainDbContext.Categories
                .OfType<PaymentCategoryModel>()
                .Where(pc => pc.IsWants)
                .AsQueryable();

            return await GetOrderedPaymentCategoriesQuery(
                    wantsCategoriesQuery,
                    orderBy,
                    order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<PaymentCategoryModel>?> GetSavingCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var savingsCategoriesQuery = _mainDbContext.Categories
                .OfType<PaymentCategoryModel>()
                .Where(pc => pc.IsSavings)
                .AsQueryable();

            return await GetOrderedPaymentCategoriesQuery(
                    savingsCategoriesQuery,
                    orderBy,
                    order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Guid> CreateCategoryBaseEntityAsync(CategoryModel newCategoryBase)
        {
            _mainDbContext.Categories.Add(newCategoryBase);
            await _mainDbContext.SaveChangesAsync();
            return newCategoryBase.Id;
        }

        public async Task<bool> UpdateCategoryBaseEntityDataAsync(CategoryModel categoryBase)
        {
            _mainDbContext.Categories.Update(categoryBase);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCategoryBaseAsync(CategoryModel categoryBase)
        {
            _mainDbContext.Categories.Remove(categoryBase);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public Task<IEnumerable<IncomeCategoryModel>?> GetIncomeCategoryEntitiesAsync(int page, int pageSize, string? orderBy, string? order)
        {
            throw new NotImplementedException();
        }
    }
}
