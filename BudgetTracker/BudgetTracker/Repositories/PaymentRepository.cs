using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Infrastructure.Type;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Models.Records;
using BudgetTracker.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BudgetTracker.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly MainDbContext _mainDbContext;
        private readonly Dictionary<string, Expression<Func<PaymentModel, object>>> _orderReguralPaymentSelectors;
        private readonly Dictionary<string, Expression<Func<PlannedPayment, object>>> _orderPlannedPaymentSelectors;

        public PaymentRepository(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
            _orderReguralPaymentSelectors = new Dictionary<string, Expression<Func<PaymentModel, object>>>
            {
                { DbOrderTypes.DateUpdated.ToLower(), p => p.DateUpdated },
                { DbOrderTypes.Price.ToLower(), p => p.Price },
                { DbOrderTypes.Refund.ToLower(), p => p.Refund },
                { DbOrderTypes.PaidFirst.ToLower(), p => p.IsPaid }
            };

            _orderPlannedPaymentSelectors = new Dictionary<string, Expression<Func<PlannedPayment, object>>>
            {
                { DbOrderTypes.DateUpdated.ToLower(), p => p.DateUpdated },
                { DbOrderTypes.Estimated.ToLower(), p => p.Estimated },
                { DbOrderTypes.RealPrice.ToLower(), p => p.RealPrice },
                { DbOrderTypes.PaidFirst.ToLower(), p => p.IsPaid }
            };
        }

        public async Task<IEnumerable<PaymentModel>?> GetBudgetPaymentEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var getBudgetPaymentsQuery = _mainDbContext.Payments
                .OfType<PaymentModel>()
                .Where(p => p.IdBudget == guid)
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

        public async Task<PaymentModel?> GetPaymentEntityAsync(Guid guid)
        {
            var getPaymentQuery = _mainDbContext.Payments
                .OfType<PaymentModel>()
                .Where(p => p.Id == guid)
                .FirstOrDefaultAsync();

            return await getPaymentQuery;
        }

        public async Task<IEnumerable<PlannedPayment>?> GetBudgetPlannedPaymentEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var getBudgetPlannedPaymentsQuery = _mainDbContext.Payments
                .OfType<PlannedPayment>()
                .Where(p => p.IdBudget == guid)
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
                var paymentCategoryEntity = await _mainDbContext.Categories
                    .Where(c => c.Id == idPaymentCategory)
                    .FirstOrDefaultAsync();

                if (paymentCategoryEntity == null)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                _mainDbContext.Payments.Add(newPaymentBase);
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

                _mainDbContext.Payments.Update(newPaymentData);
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

                _mainDbContext.Payments.Remove(payment);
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

        public async Task<PlannedPayment?> GetPlannedPaymentEntityAsync(Guid guid)
        {
            var getPlannedPaymentQuery = _mainDbContext.Payments
                .OfType<PlannedPayment>()
                .Where(p => p.Id == guid)
                .FirstOrDefaultAsync();

            return await getPlannedPaymentQuery;
        }

        public async Task<bool> UpdatPaymentStatusEntityAsync(PaymentBase payment)
        {
            _mainDbContext.Payments.Update(payment);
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
                .FirstOrDefaultAsync();
        }

        public async Task<Dictionary<PaymentModel, PaymentCategoryAssignmentModel?>> GetBudgetReguralPaymentWithAssignmentEntitiesAsync(
            Guid guid)
        {
            var reguralPaymentQuery = await _mainDbContext.Payments
                .Where(p => p is PaymentModel && p.IdBudget == guid)
                .OfType<PaymentModel>()
                .GroupJoin(
                    _mainDbContext.PaymentCategoryAssignments,
                    right => right.Id,
                    left => left.IdPayment,
                    (right, matches) => new { right, matches }
                )
                .SelectMany(
                    x => x.matches.DefaultIfEmpty(),
                    (x, match) => new
                    {
                        Payment = x.right,
                        PaymentAssignment = match
                    }
                )
                .ToListAsync();

            var result = new Dictionary<PaymentModel, PaymentCategoryAssignmentModel?>();

            foreach (var queryResult in reguralPaymentQuery)
            {
                result.Add(queryResult.Payment, queryResult.PaymentAssignment);
            }

            return result;
        }

        public async Task<Dictionary<PlannedPayment, PaymentCategoryAssignmentModel?>> GetBudgetPlannedPaymentWithAssignmentEntitiesAsync(
            Guid guid)
        {
            var plannedPaymentQuery = await _mainDbContext.Payments
                .Where(p => p is PlannedPayment && p.IdBudget == guid)
                .OfType<PlannedPayment>()
                .GroupJoin(
                    _mainDbContext.PaymentCategoryAssignments,
                    right => right.Id,
                    left => left.IdPayment,
                    (right, matches) => new { right, matches }
                )
                .SelectMany(
                    x => x.matches.DefaultIfEmpty(),
                    (x, match) => new
                    {
                        PlannedPayment = x.right,
                        PaymentAssignment = match
                    }
                )
                .ToListAsync();

            var result = new Dictionary<PlannedPayment, PaymentCategoryAssignmentModel?>();

            foreach (var queryResult in plannedPaymentQuery)
            {
                result.Add(queryResult.PlannedPayment, queryResult.PaymentAssignment);
            }

            return result;
        }

        public async Task<Dictionary<PaymentModel, PaymentCategoryAssignmentModel?>> GetReguralPaymentWithAssignmentEntitiesInRangeAsync(
            DateTime fromDate,
            DateTime toDate)
        {
            var query = await _mainDbContext.Budget
                .Where(b => b.DateStart >= fromDate && b.DateStart <= toDate)
                .Join(_mainDbContext.Payments,
                    budget => budget.Id,
                    payment => payment.IdBudget,
                    (budget, payment) => new { budget, payment })
                .Where(x => x.payment is PaymentModel)
                .Select(x => x.payment)
                .OfType<PaymentModel>()
                .GroupJoin(_mainDbContext.PaymentCategoryAssignments,
                    payment => payment.Id,
                    paymentCategory => paymentCategory.IdPayment,
                    (payment, paymentCategory) => new { payment, paymentCategory })
                .SelectMany(
                    x => x.paymentCategory.DefaultIfEmpty(),
                    (x, match) => new
                    {
                        Payment = x.payment,
                        PaymentAssignment = match
                    }
                ).ToListAsync();

            var result = new Dictionary<PaymentModel, PaymentCategoryAssignmentModel?>();

            foreach (var queryResult in query)
            {
                result.Add(queryResult.Payment, queryResult.PaymentAssignment);
            }

            return result;
        }

        public async Task<Dictionary<PlannedPayment, PaymentCategoryAssignmentModel?>> GetPlannedPaymentWithAssignmentEntitiesInRangeAsync(
            DateTime fromDate,
            DateTime toDate)
        {
            var query = await _mainDbContext.Budget
                .Where(b => b.DateStart >= fromDate && b.DateStart <= toDate)
                .Join(_mainDbContext.Payments,
                    budget => budget.Id,
                    payment => payment.IdBudget,
                    (budget, payment) => new { budget, payment })
                .Where(x => x.payment is PlannedPayment)
                .Select(x => x.payment)
                .OfType<PlannedPayment>()
                .GroupJoin(_mainDbContext.PaymentCategoryAssignments,
                    payment => payment.Id,
                    paymentCategory => paymentCategory.IdPayment,
                    (payment, paymentCategory) => new { payment, paymentCategory })
                .SelectMany(
                    x => x.paymentCategory.DefaultIfEmpty(),
                    (x, match) => new
                    {
                        Payment = x.payment,
                        PaymentAssignment = match
                    }
                ).ToListAsync();

            var result = new Dictionary<PlannedPayment, PaymentCategoryAssignmentModel?>();

            foreach (var queryResult in query)
            {
                result.Add(queryResult.Payment, queryResult.PaymentAssignment);
            }

            return result;
        }

        public async Task<IEnumerable<PaymentBase>> GetBudgetPaymentsBaseAsync(Guid guid)
        {
            return await _mainDbContext.Payments
                .Where(p => p.IdBudget == guid)
                .ToListAsync();
        }

        public async Task<IEnumerable<PaymentsAssignmentsCategories>> GetPaidPaymentsInBudgetAsync(
    Guid guid,
    CategoryType type)
        {

            var paymentsQuery = _mainDbContext.Payments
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
                    _mainDbContext.Categories,
                    paymentAssignment => paymentAssignment.Assignment.IdCategory,
                    category => category.Id,
                    (paymentAssignment, category) => new
                    {
                        paymentAssignment.Payment,
                        paymentAssignment.Assignment,
                        Category = category
                    })
                .Select(x => new PaymentsAssignmentsCategories
                {
                    Payment = x.Payment,
                    Assignment = x.Assignment,
                    Category = (PaymentCategoryModel)x.Category
                });

            switch (type)
            {
                case CategoryType.NEEDS:
                    return await paymentsQuery
                        .Where(p => p.Category.IsNeeds)
                        .ToListAsync();

                case CategoryType.WANTS:
                    return await paymentsQuery
                        .Where(p => p.Category.IsWants)
                        .ToListAsync();

                case CategoryType.SAVINGS:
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
            CategoryType type)
        {
            var paymentsQuery = _mainDbContext.Budget
                .AsQueryable()
                .Where(
                    budget => budget.DateStart >= fromDate &&
                    budget.DateStart <= toDate)
                .Join(
                    _mainDbContext.Payments,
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
                _mainDbContext.Categories,
                    paymentAssignment => paymentAssignment.Assignment.IdCategory,
                    category => category.Id,
                    (paymentAssignment, category) => new
                    {
                        paymentAssignment.Payment,
                        paymentAssignment.Assignment,
                        Category = category,
                    })
                .Select(x => new PaymentsAssignmentsCategories
                {
                    Payment = x.Payment,
                    Assignment = x.Assignment,
                    Category = (PaymentCategoryModel)x.Category
                });

            switch (type)
            {
                case CategoryType.NEEDS:
                    return await paymentsQuery
                        .Where(p => p.Category.IsNeeds)
                        .ToListAsync();

                case CategoryType.WANTS:
                    return await paymentsQuery
                        .Where(p => p.Category.IsWants)
                        .ToListAsync();

                case CategoryType.SAVINGS:
                    return await paymentsQuery
                        .Where(p => p.Category.IsSavings)
                        .ToListAsync();
                default:
                    throw new Exception($"Category {type} not supported");
            }
        }
    }
}
