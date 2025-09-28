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
        private readonly Dictionary<string, Expression<Func<IncomeCategoryModel, object>>> _orderIncomeCategorySelectors;

        public CategoryRepository(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
            _orderPaymentCategorySelectors = new Dictionary<string, Expression<Func<PaymentCategoryModel, object>>>
             {
                 { DbOrderTypes.DateUpdated.ToLower(), i => i.DateUpdated },
                 { DbOrderTypes.Name.ToLower(), i => i.Name }
            };

            _orderIncomeCategorySelectors = new Dictionary<string, Expression<Func<IncomeCategoryModel, object>>>
            {
                 { DbOrderTypes.DateUpdated.ToLower(), i => i.DateUpdated },
                 { DbOrderTypes.Name.ToLower(), i => i.Name }
            };
        }

        private bool IsDescCategory(string? order)
        {
            bool isDescOrder = true;
            if (!string.IsNullOrEmpty(order) && !order.ToLower().Equals(DbOrderTypes.Order))
            {
                isDescOrder = false;
            }
            return isDescOrder;
        }

        private IQueryable<PaymentCategoryModel> GetArrangedPaymentsQuery(
            IQueryable<PaymentCategoryModel> paymentCategoryQuery,
            string? orderBy,
            string? order)
        {
            if (!string.IsNullOrEmpty(orderBy))
            {
                bool isDescOrder = IsDescCategory(order);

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

        private IQueryable<IncomeCategoryModel> GetArrangedIncomesQuery(
            IQueryable<IncomeCategoryModel> incomeCategoryQuery,
            string? orderBy,
            string? order)
        {
            if (!string.IsNullOrEmpty(orderBy))
            {
                bool isDescOrder = IsDescCategory(order);

                if (_orderIncomeCategorySelectors.TryGetValue(orderBy.ToLower(), out var orderSelector))
                {
                    incomeCategoryQuery = isDescOrder ?
                        incomeCategoryQuery.OrderByDescending(orderSelector) :
                        incomeCategoryQuery.OrderBy(orderSelector);
                }
            }
            else
            {
                incomeCategoryQuery = incomeCategoryQuery
                    .OrderByDescending(p => p.DateUpdated);
            }

            return incomeCategoryQuery;
        }

        public async Task<PaymentCategoryAssignmentModel?> GetPaymentAssignmentEntityAsyncByPaymentId(
            Guid id)
        {
            return await _mainDbContext.PaymentCategoryAssignments
                .Where(pca => pca.IdPayment == id)
                .FirstOrDefaultAsync();
        }

        public async Task<PaymentCategoryModel?> GetCategoryBaseEntityAsync(Guid id)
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

            return await GetArrangedPaymentsQuery(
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

            return await GetArrangedPaymentsQuery(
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

            return await GetArrangedPaymentsQuery(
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

        public async Task<bool> DeleteIncomeCategoryAsync(CategoryModel categoryBase)
        {
            _mainDbContext.Categories.Remove(categoryBase);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<IncomeCategoryModel>?> GetIncomeCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var incomeCategoriesQuery = _mainDbContext.Categories
                .OfType<IncomeCategoryModel>()
                .AsQueryable();

            return await GetArrangedIncomesQuery(
                    incomeCategoriesQuery,
                    orderBy,
                    order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IncomeCategoryModel?> GetIncomeCategoryEntityAsync(Guid id)
        {
            return await _mainDbContext.Categories
                .OfType<IncomeCategoryModel>()
                .Where(ic => ic.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<IncomeCategoryAssignmentModel?> GetIncomeAssignmentEntityAsync(Guid guid)
        {
            return await _mainDbContext.IncomeCategoryAssignments
                .Where(ica => ica.IdIncome == guid)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeletePaymentCategoryAsync(
            CategoryModel paymentCategory,
            Guid? paymentGuid)
        {
            using var transaction = await _mainDbContext.Database.BeginTransactionAsync();
            try
            {
                if (paymentGuid.HasValue)
                {
                    var entityToUpdate = await _mainDbContext.Payments
                        .Where(p => p.Id == paymentGuid.Value)
                        .FirstAsync();

                    entityToUpdate.IsPaid = false;

                    _mainDbContext.Payments.Update(entityToUpdate);
                    await _mainDbContext.SaveChangesAsync();
                }

                _mainDbContext.Categories.Remove(paymentCategory);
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

        public async Task<PaymentCategoryModel?> GetPaymentCategoryEntityAsync(Guid guid)
        {
            return await _mainDbContext.Categories
                .Where(c => c.Id == guid)
                .OfType<PaymentCategoryModel>()
                .GroupJoin(
                    _mainDbContext.PaymentCategoryAssignments,
                    c => c.Id,
                    pca => pca.IdCategory,
                    (c, pca) => new
                    {
                        Category = c,
                        CategoryAssignment = pca
                    })
                .SelectMany(
                    c => c.CategoryAssignment.DefaultIfEmpty(),
                    (c, pca) => new PaymentCategoryModel
                    {
                        Id = c.Category.Id,
                        Name = c.Category.Name,
                        Description = c.Category.Description,
                        DateUpdated = c.Category.DateUpdated,
                        IsNeeds = c.Category.IsNeeds,
                        IsWants = c.Category.IsWants,
                        IsSavings = c.Category.IsSavings,
                        PaymentAssignment = pca
                    })
                .FirstOrDefaultAsync();
        }
    }
}
