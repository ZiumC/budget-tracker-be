using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels.Payment;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BudgetTracker.Services.DatabaseServices
{
    public class PaymentDbService : IPaymentDbService
    {
        private readonly MainDbContext _mainDbContext;
        private readonly Dictionary<string, Expression<Func<Payment, object>>> _orderReguralPaymentSelectors;
        private readonly Dictionary<string, Expression<Func<PlannedPayment, object>>> _orderPlannedPaymentSelectors;

        public PaymentDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
            _orderReguralPaymentSelectors = new Dictionary<string, Expression<Func<Payment, object>>>
            {
                { DbServiceConfig.DateUpdated.ToLower(), p => p.DateUpdated },
                { DbServiceConfig.Price.ToLower(), p => p.Price },
                { DbServiceConfig.Refund.ToLower(), p => p.Refund },
                { DbServiceConfig.PaidFirst.ToLower(), p => p.IsPaid }
            };

            _orderPlannedPaymentSelectors = new Dictionary<string, Expression<Func<PlannedPayment, object>>>
            {
                { DbServiceConfig.DateUpdated.ToLower(), p => p.DateUpdated },
                { DbServiceConfig.Estimated.ToLower(), p => p.Estimated },
                { DbServiceConfig.RealPrice.ToLower(), p => p.RealPrice },
                { DbServiceConfig.PaidFirst.ToLower(), p => p.IsPaid }
            };
        }

        public async Task<IEnumerable<Payment>?> GetBudgetPaymentEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var getBudgetPaymentsQuery = _mainDbContext.Payments
                .OfType<Payment>()
                .Where(p => p.IdBudget == guid)
                .AsQueryable();

            if (!string.IsNullOrEmpty(orderBy))
            {
                bool isDescOrder = true;
                if (!string.IsNullOrEmpty(order) && !order.ToLower().Equals(DbServiceConfig.Order))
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

        public async Task<Payment?> GetPaymentEntityAsync(Guid guid)
        {
            var getPaymentQuery = _mainDbContext.Payments
                .OfType<Payment>()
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
                if (!string.IsNullOrEmpty(order) && !order.ToLower().Equals(DbServiceConfig.Order))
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

        public async Task<Guid?> CreateBudgetPaymentEntityAsync(
            Payment newPayment,
            Guid idPaymentCategory,
            string? comment)
        {
            await using var transaction = await _mainDbContext.Database.BeginTransactionAsync();

            try
            {
                var categoryAssignment = new PaymentCategoryAssignment
                {
                    DateUpdated = DateTime.Now,
                    Comment = comment,
                    IdPaymentCategory = idPaymentCategory
                };

                _mainDbContext.PaymentCategoryAssignments.Add(categoryAssignment);
                await _mainDbContext.SaveChangesAsync();

                newPayment.IdCategoryAssignment = categoryAssignment.Id;
                _mainDbContext.Payments.Add(newPayment);
                await _mainDbContext.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
            }

            return newPayment.Id;
        }

        public async Task<Guid?> CreateBudgetPlannedPaymentEntityAsync(
            PlannedPayment newPlannedPayment,
            Guid idPaymentCategory,
            string? comment)
        {
            await using var transaction = await _mainDbContext.Database.BeginTransactionAsync();

            try
            {
                var categoryAssignment = new PaymentCategoryAssignment
                {
                    DateUpdated = DateTime.Now,
                    Comment = comment,
                    IdPaymentCategory = idPaymentCategory
                };

                _mainDbContext.PaymentCategoryAssignments.Add(categoryAssignment);
                await _mainDbContext.SaveChangesAsync();

                newPlannedPayment.IdCategoryAssignment = categoryAssignment.Id;
                _mainDbContext.Payments.Add(newPlannedPayment);
                await _mainDbContext.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
            }

            return newPlannedPayment.Id;
        }

        public async Task<bool> UpdatPaymentBaseEntityDataWithAssignmentAsync(
            PaymentBase payment,
            Guid idPaymentCategory,
            string? comment)
        {
            await using var transaction = await _mainDbContext.Database.BeginTransactionAsync();

            try
            {
                var oldCategoryAssignment = await _mainDbContext.PaymentCategoryAssignments
                    .Where(pca => pca.Id == payment.IdCategoryAssignment)
                    .FirstAsync();
                _mainDbContext.PaymentCategoryAssignments.Remove(oldCategoryAssignment);
                await _mainDbContext.SaveChangesAsync();

                var newCategoryAssignment = new PaymentCategoryAssignment
                {
                    DateUpdated = DateTime.Now,
                    Comment = comment,
                    IdPaymentCategory = idPaymentCategory
                };
                _mainDbContext.PaymentCategoryAssignments.Add(newCategoryAssignment);
                await _mainDbContext.SaveChangesAsync();

                payment.IdCategoryAssignment = newCategoryAssignment.Id;
                _mainDbContext.Payments.Add(payment);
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

        public async Task<bool> DeletePaymentBaseEntity(PaymentBase payment)
        {
            _mainDbContext.Payments.Remove(payment);
            await _mainDbContext.SaveChangesAsync();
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

        public async Task<bool> UpdatPaymentBaseEntityDataAsync(PaymentBase payment)
        {
            _mainDbContext.Payments.Update(payment);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }
    }
}
