using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.DatabaseModels;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BudgetTracker.Services.DatabaseServices
{
    public class PaymentDbService : IPaymentDbService
    {
        private readonly MainDbContext _mainDbContext;
        private readonly Dictionary<string, Expression<Func<Payment, object>>> _orderPaymentSelectors;
        private readonly Dictionary<string, Expression<Func<PlannedPayment, object>>> _orderPlannedPaymentSelectors;

        public PaymentDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
            _orderPaymentSelectors = new Dictionary<string, Expression<Func<Payment, object>>>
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
            var getBudgetPaymentsQuery = _mainDbContext.Payment
                .Where(p => p.IdBudget == guid)
                .AsQueryable();

            if (!string.IsNullOrEmpty(orderBy))
            {
                bool isDescOrder = true;
                if (!string.IsNullOrEmpty(order) && !order.ToLower().Equals(DbServiceConfig.Order))
                {
                    isDescOrder = false;
                }

                if (_orderPaymentSelectors.TryGetValue(orderBy.ToLower(), out var orderSelector))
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
            var getPaymentQuery = _mainDbContext.Payment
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
            var getBudgetPlannedPaymentsQuery = _mainDbContext.PlannedPayment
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

        public async Task<Guid?> CreateBudgetPaymentEntityAsync(Payment newPayment)
        {
            _mainDbContext.Payment.Add(newPayment);
            await _mainDbContext.SaveChangesAsync();
            return newPayment.Id;
        }

        public async Task<Guid?> CreateBudgetPlannedPaymentEntityAsync(PlannedPayment newPlannedPayment)
        {
            _mainDbContext.PlannedPayment.Add(newPlannedPayment);
            await _mainDbContext.SaveChangesAsync();
            return newPlannedPayment.Id;
        }

        public async Task<bool> UpdatPaymentEntityDataAsync(Payment payment)
        {
            _mainDbContext.Payment.Update(payment);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePaymentEntity(Payment payment)
        {
            _mainDbContext.Payment.Remove(payment);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        //public async Task<int> GetBudgetPaymentsCountAsync(
        //    Guid guid,
        //    DateTime? fromDate,
        //    DateTime? toDate)
        //{
        //    var getBudgetPaymentsQuery = _mainDbContext.Payment
        //        .Where(p => p.IdBudget == guid)
        //        .AsQueryable();

        //    if (fromDate.HasValue)
        //    {
        //        getBudgetPaymentsQuery = getBudgetPaymentsQuery
        //            .Where(p => p.DateUpdated.Date >= fromDate.Value.Date);
        //    }

        //    if (toDate.HasValue)
        //    {
        //        getBudgetPaymentsQuery = getBudgetPaymentsQuery
        //            .Where(p => p.DateUpdated.Date <= toDate.Value.Date);
        //    }

        //    return await getBudgetPaymentsQuery.CountAsync();
        //}

        public async Task<PlannedPayment?> GetPlannedPaymentEntityAsync(Guid guid)
        {
            var getPlannedPaymentQuery = _mainDbContext.PlannedPayment
                .Where(p => p.Id == guid)
                .FirstOrDefaultAsync();

            return await getPlannedPaymentQuery;
        }

        public async Task<bool> DeletePlannedPaymentEntity(PlannedPayment plannedPayment)
        {
            _mainDbContext.PlannedPayment.Remove(plannedPayment);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdatPlannedPaymentEntityDataAsync(PlannedPayment plannedPayment)
        {
            _mainDbContext.PlannedPayment.Update(plannedPayment);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }
    }
}
