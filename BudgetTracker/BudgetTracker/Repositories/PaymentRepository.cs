using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Infrastructure.Type;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Records;
using BudgetTracker.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BudgetTracker.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly MainDbContext _mainDbContext;
        private readonly Dictionary<string, Expression<Func<RegularPaymentModel, object>>> _orderReguralPaymentSelectors;
        private readonly Dictionary<string, Expression<Func<PlannedPaymentModel, object>>> _orderPlannedPaymentSelectors;

        public PaymentRepository(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
            _orderReguralPaymentSelectors = new Dictionary<string, Expression<Func<RegularPaymentModel, object>>>
            {
                { DbOrderTypes.DateUpdated.ToLower(), p => p.DateUpdated },
                { DbOrderTypes.Price.ToLower(), p => p.Price },
                { DbOrderTypes.Refund.ToLower(), p => p.Refund },
                { DbOrderTypes.PaidFirst.ToLower(), p => p.IsPaid }
            };

            _orderPlannedPaymentSelectors = new Dictionary<string, Expression<Func<PlannedPaymentModel, object>>>
            {
                { DbOrderTypes.DateUpdated.ToLower(), p => p.DateUpdated },
                { DbOrderTypes.Estimated.ToLower(), p => p.Estimated },
                { DbOrderTypes.RealPrice.ToLower(), p => p.RealPrice },
                { DbOrderTypes.PaidFirst.ToLower(), p => p.IsPaid }
            };
        }

        public async Task<IEnumerable<RegularPaymentModel>?> GetBudgetPaymentEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var getBudgetPaymentsQuery = _mainDbContext.Payment
                .OfType<RegularPaymentModel>()
                .Where(p => p.IdBudget == guid)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(orderBy))
            {
                bool isDescOrder = true;
                if (!string.IsNullOrEmpty(order) && !order.ToLower().Equals(DbOrderTypes.Order))
                {
                    isDescOrder = false;
                }

                if (_orderReguralPaymentSelectors.TryGetValue(orderBy.ToLower(), out var orderSelector))
                {
                    getBudgetPaymentsQuery = isDescOrder ?
                        getBudgetPaymentsQuery.OrderByDescending(orderSelector) :
                        getBudgetPaymentsQuery.OrderBy(orderSelector);
                }
            }
            else
            {
                getBudgetPaymentsQuery = getBudgetPaymentsQuery
                    .OrderByDescending(p => p.DateUpdated);
            }

            return await getBudgetPaymentsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<RegularPaymentModel?> GetPaymentEntityAsync(Guid guid)
        {
            var getPaymentQuery = _mainDbContext.Payment
                .OfType<RegularPaymentModel>()
                .Where(p => p.Id == guid)
                .FirstOrDefaultAsync();

            return await getPaymentQuery;
        }

        public async Task<IEnumerable<PlannedPaymentModel>?> GetBudgetPlannedPaymentEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var getBudgetPlannedPaymentsQuery = _mainDbContext.Payment
                .OfType<PlannedPaymentModel>()
                .Where(p => p.IdBudget == guid)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(orderBy))
            {
                bool isDescOrder = true;
                if (!string.IsNullOrEmpty(order) && !order.ToLower().Equals(DbOrderTypes.Order))
                {
                    isDescOrder = false;
                }

                if (_orderPlannedPaymentSelectors.TryGetValue(orderBy.ToLower(), out var orderSelector))
                {
                    getBudgetPlannedPaymentsQuery = isDescOrder ?
                        getBudgetPlannedPaymentsQuery.OrderByDescending(orderSelector) :
                        getBudgetPlannedPaymentsQuery.OrderBy(orderSelector);
                }
            }
            else
            {
                getBudgetPlannedPaymentsQuery = getBudgetPlannedPaymentsQuery
                    .OrderByDescending(p => p.DateUpdated);
            }


            return await getBudgetPlannedPaymentsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Guid?> CreateBudgetPaymentBaseEntityAsync(
            PaymentBase newPaymentBase,
            Guid idPaymentCategory,
            string? comment)
        {
            await using var transaction = await _mainDbContext.Database.BeginTransactionAsync();

            try
            {
                var paymentCategoryEntity = await _mainDbContext.Category
                    .Where(c => c.Id == idPaymentCategory)
                    .FirstOrDefaultAsync();

                if (paymentCategoryEntity == null)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                _mainDbContext.Payment.Add(newPaymentBase);
                await _mainDbContext.SaveChangesAsync();

                var categoryAssignment = new PaymentCategoryAssignmentModel
                {
                    DateUpdated = DateTime.Now,
                    Comment = comment,
                    IdCategory = idPaymentCategory,
                    IdPayment = newPaymentBase.Id
                };

                _mainDbContext.PaymentCategoryAssignments.Add(categoryAssignment);
                await _mainDbContext.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                return null;
            }

            return newPaymentBase.Id;
        }

        public async Task<bool> UpdatPaymentBaseEntityAsync(
            PaymentBase newPaymentData,
            PaymentCategoryAssignmentModel? newCategoryAssignmentData)
        {
            await using var transaction = await _mainDbContext.Database.BeginTransactionAsync();

            try
            {
                if (newCategoryAssignmentData != null)
                {
                    _mainDbContext.PaymentCategoryAssignments.Update(newCategoryAssignmentData);
                    await _mainDbContext.SaveChangesAsync();
                }

                _mainDbContext.Payment.Update(newPaymentData);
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

        public async Task<bool> DeletePaymentBaseAsync(
            PaymentBase payment,
            PaymentCategoryAssignmentModel? categoryAssignment)
        {
            await using var transaction = await _mainDbContext.Database.BeginTransactionAsync();
            try
            {
                if (categoryAssignment != null)
                {
                    _mainDbContext.PaymentCategoryAssignments.Remove(categoryAssignment);
                    await _mainDbContext.SaveChangesAsync();
                }

                _mainDbContext.Payment.Remove(payment);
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

        public async Task<PlannedPaymentModel?> GetPlannedPaymentEntityAsync(Guid guid)
        {
            var getPlannedPaymentQuery = _mainDbContext.Payment
                .OfType<PlannedPaymentModel>()
                .Where(p => p.Id == guid)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return await getPlannedPaymentQuery;
        }

        public async Task<bool> UpdatPaymentStatusEntityAsync(PaymentBase payment)
        {
            _mainDbContext.Payment.Update(payment);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CreatePaymentAssignmentAsync(
            PaymentCategoryAssignmentModel newPaymentAssignment)
        {
            _mainDbContext.PaymentCategoryAssignments.Add(newPaymentAssignment);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<PaymentCategoryAssignmentModel?> GetPaymentBaseAssignmentAsync(Guid guid)
        {
            return await _mainDbContext.PaymentCategoryAssignments
                .Where(pca => pca.IdPayment == guid)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<PaymentCategory>> GetBudgetPaymentCategoryEntitiesAsync(
            Guid guid)
        {
            var query = from p in _mainDbContext.Payment
                        where p.IdBudget == guid
                        join pca in _mainDbContext.PaymentCategoryAssignments on p.Id equals pca.IdPayment into assignmentGroup
                        from pca in assignmentGroup.DefaultIfEmpty()
                        join c in _mainDbContext.Category on pca.IdCategory equals c.Id into categoryGroup
                        from c in categoryGroup.DefaultIfEmpty()
                        select new PaymentCategory
                        {
                            Payment = p,
                            Category = c
                        };

            return await query
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<PaymentCategory>> GetBudgetPaymentCategoryEntitiesInRangeAsync(
            DateTime dateFrom,
            DateTime dateTo)
        {
            var query = from b in _mainDbContext.Budget
                        where b.DateStart >= dateFrom && b.DateStart <= dateTo
                        join p in _mainDbContext.Payment on b.Id equals p.IdBudget
                        join pca in _mainDbContext.PaymentCategoryAssignments on p.Id equals pca.IdPayment into assignmentGroup
                        from pca in assignmentGroup.DefaultIfEmpty()
                        join c in _mainDbContext.Category on pca.IdCategory equals c.Id into categoryGroup
                        from c in categoryGroup.DefaultIfEmpty()
                        select new PaymentCategory
                        {
                            Payment = p,
                            Category = c
                        };

            return await query
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<PaymentBase>> GetBudgetPaymentsBaseAsync(Guid guid)
        {
            return await _mainDbContext.Payment
                .Where(p => p.IdBudget == guid)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<PaymentsAssignmentsCategories>> GetPaidPaymentsInBudgetAsync(
            Guid guid,
            PaymentCategoryEnum type)
        {

            var paymentsQuery = _mainDbContext.Payment
                .AsQueryable()
                .Where(
                    payment => payment.IdBudget == guid &&
                    payment.IsPaid == true)
                .Join(
                    _mainDbContext.PaymentCategoryAssignments,
                    payment => payment.Id,
                    assignment => assignment.IdPayment,
                    (payment, assignment) => new
                    {
                        Payment = payment,
                        Assignment = assignment
                    })
                .Join(
                    _mainDbContext.Category,
                    paymentAssignment => paymentAssignment.Assignment.IdCategory,
                    category => category.Id,
                    (paymentAssignment, category) => new
                    {
                        paymentAssignment.Payment,
                        paymentAssignment.Assignment,
                        Category = category
                    })
                .AsNoTracking()
                .Select(x => new PaymentsAssignmentsCategories
                {
                    Payment = x.Payment,
                    Assignment = x.Assignment,
                    Category = (PaymentCategoryModel)x.Category
                });

            switch (type)
            {
                case PaymentCategoryEnum.NEEDS:
                    return await paymentsQuery
                        .Where(p => p.Category.IsNeeds)
                        .ToListAsync();

                case PaymentCategoryEnum.WANTS:
                    return await paymentsQuery
                        .Where(p => p.Category.IsWants)
                        .ToListAsync();

                case PaymentCategoryEnum.SAVINGS:
                    return await paymentsQuery
                        .Where(p => p.Category.IsSavings)
                        .ToListAsync();
                default:
                    throw new Exception($"Category {type} not supported");
            }
        }

        public async Task<IEnumerable<PaymentsAssignmentsCategories>> GePaidPaymentsInBudgetRangeAsync(
            DateTime fromDate,
            DateTime toDate,
            PaymentCategoryEnum type)
        {
            var paymentsQuery = _mainDbContext.Budget
                .AsQueryable()
                .Where(
                    budget => budget.DateStart >= fromDate &&
                    budget.DateStart <= toDate)
                .Join(
                    _mainDbContext.Payment,
                    budget => budget.Id,
                    payment => payment.IdBudget,
                    (budget, payment) => payment)
                .Where(x => x.IsPaid == true)
                .Join(
                    _mainDbContext.PaymentCategoryAssignments,
                    payment => payment.Id,
                    assignment => assignment.IdPayment,
                    (payment, assignment) => new
                    {
                        Payment = payment,
                        Assignment = assignment
                    })
                .Join(
                _mainDbContext.Category,
                    paymentAssignment => paymentAssignment.Assignment.IdCategory,
                    category => category.Id,
                    (paymentAssignment, category) => new
                    {
                        paymentAssignment.Payment,
                        paymentAssignment.Assignment,
                        Category = category,
                    })
                .AsNoTracking()
                .Select(x => new PaymentsAssignmentsCategories
                {
                    Payment = x.Payment,
                    Assignment = x.Assignment,
                    Category = (PaymentCategoryModel)x.Category
                });

            switch (type)
            {
                case PaymentCategoryEnum.NEEDS:
                    return await paymentsQuery
                        .Where(p => p.Category.IsNeeds)
                        .ToListAsync();

                case PaymentCategoryEnum.WANTS:
                    return await paymentsQuery
                        .Where(p => p.Category.IsWants)
                        .ToListAsync();

                case PaymentCategoryEnum.SAVINGS:
                    return await paymentsQuery
                        .Where(p => p.Category.IsSavings)
                        .ToListAsync();
                default:
                    throw new Exception($"Category {type} not supported");
            }
        }
    }
}
