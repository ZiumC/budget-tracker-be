using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Models.DatabaseModels.MainDb.Income;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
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

        public async Task<PaymentCategoryAssignmentModel?> GetPaymentAssignmentEntityAsync(
            Guid id)
        {
            return await _mainDbContext.PaymentCategoryAssignments
                .Where(pca => pca.IdPayment == id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<PaymentCategoryModel?> GetCategoryBaseEntityAsync(Guid? id)
        {
            return await _mainDbContext.Category
                .OfType<PaymentCategoryModel>()
                .Where(c => c.Id == id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<PaymentCategoryModel>?> GetNeedsCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var needsCategoriesQuery = _mainDbContext.Category
                .OfType<PaymentCategoryModel>()
                .Where(pc => pc.IsNeeds)
                .AsNoTracking()
                .AsQueryable();

            return await GetArrangedPaymentsQuery(
                    needsCategoriesQuery,
                    orderBy,
                    order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<PaymentCategoryModel>?> GetWantsCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var wantsCategoriesQuery = _mainDbContext.Category
                .OfType<PaymentCategoryModel>()
                .Where(pc => pc.IsWants)
                .AsNoTracking()
                .AsQueryable();

            return await GetArrangedPaymentsQuery(
                    wantsCategoriesQuery,
                    orderBy,
                    order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<PaymentCategoryModel>?> GetSavingCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var savingsCategoriesQuery = _mainDbContext.Category
                .OfType<PaymentCategoryModel>()
                .Where(pc => pc.IsSavings)
                .AsNoTracking()
                .AsQueryable();

            return await GetArrangedPaymentsQuery(
                    savingsCategoriesQuery,
                    orderBy,
                    order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Guid> CreateCategoryBaseEntityAsync(CategoryModel newCategoryBase)
        {
            _mainDbContext.Category.Add(newCategoryBase);
            await _mainDbContext.SaveChangesAsync();
            return newCategoryBase.Id;
        }

        public async Task<bool> UpdateCategoryBaseEntityDataAsync(CategoryModel categoryBase)
        {
            _mainDbContext.Category.Update(categoryBase);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteIncomeCategoryAsync(CategoryModel categoryBase)
        {
            _mainDbContext.Category.Remove(categoryBase);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<IncomeCategoryModel>?> GetIncomeCategoryEntitiesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var incomeCategoriesQuery = _mainDbContext.Category
                .OfType<IncomeCategoryModel>()
                .AsNoTracking()
                .AsQueryable();

            return await GetArrangedIncomesQuery(
                    incomeCategoriesQuery,
                    orderBy,
                    order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IncomeCategoryModel?> GetIncomeCategoryEntityAsync(Guid? id)
        {
            return await _mainDbContext.Category
                .OfType<IncomeCategoryModel>()
                .Where(ic => ic.Id == id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<IncomeCategoryAssignmentModel?> GetIncomeAssignmentEntityAsync(Guid? guid)
        {
            return await _mainDbContext.IncomeCategoryAssignments
                .Where(ica => ica.IdIncome == guid)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeletePaymentCategoryAsync(
            CategoryModel paymentCategory,
            IEnumerable<Guid?> paymentGuids)
        {
            using var transaction = await _mainDbContext.Database.BeginTransactionAsync();
            try
            {
                if (paymentGuids.Count() > 0)
                {
                    foreach (Guid? paymentGuid in paymentGuids)
                    {
                        if (!paymentGuid.HasValue)
                        {
                            continue;
                        }

                        var paymentEntity = await _mainDbContext.Payment
                        .Where(p => p.Id == paymentGuid)
                        .FirstAsync();

                        paymentEntity.IsPaid = false;

                        _mainDbContext.Payment.Update(paymentEntity);
                        await _mainDbContext.SaveChangesAsync();
                    }
                }

                _mainDbContext.Category.Remove(paymentCategory);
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

        public async Task<IEnumerable<Guid?>> GetPaymentCategoryAssignmentEntitiesAsync(Guid guid)
        {
            return await _mainDbContext.PaymentCategoryAssignments
                .Where(x => x.IdCategory == guid)
                .AsNoTracking()
                .Select(x => x.IdPayment)
                .ToListAsync();
        }
    }
}
