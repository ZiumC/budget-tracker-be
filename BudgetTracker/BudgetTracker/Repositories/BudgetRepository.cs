using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BudgetTracker.Repositories
{
    public class BudgetRepository : IBudgetRepository
    {
        private readonly MainDbContext _mainDbContext;
        private readonly Dictionary<string, Expression<Func<BudgetModel, object>>> _orderBudgetSelectors;

        public BudgetRepository(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
            _orderBudgetSelectors = new Dictionary<string, Expression<Func<BudgetModel, object>>>
             {
                 { DbOrderTypes.DateStart.ToLower(), b => b.DateStart },
             };
        }

        private IQueryable<BudgetModel> GetBudgetsQuery(
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order)
        {
            var getBudgetsQuery = _mainDbContext.Budget
                    .AsQueryable();

            if (fromDate.HasValue)
            {
                getBudgetsQuery = getBudgetsQuery
                    .Where(b => b.DateStart.Date >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                getBudgetsQuery = getBudgetsQuery
                    .Where(b => b.DateStart.Date <= toDate.Value.Date);
            }

            if (!string.IsNullOrEmpty(orderBy))
            {
                bool isDescOrder = true;
                if (!string.IsNullOrEmpty(order) && !order.ToLower().Equals(DbOrderTypes.Order))
                {
                    isDescOrder = false;
                }

                if (_orderBudgetSelectors.TryGetValue(orderBy.ToLower(), out var orderSelector))
                {
                    getBudgetsQuery = isDescOrder ?
                        getBudgetsQuery.OrderByDescending(orderSelector) :
                        getBudgetsQuery.OrderBy(orderSelector);
                }
            }
            else
            {
                getBudgetsQuery = getBudgetsQuery
                    .OrderBy(b => b.DateStart);
            }

            return getBudgetsQuery;
        }

        public async Task<BudgetModel?> GetBudgetEntityAsync(Guid guid)
        {
            var getBudgetQuery = _mainDbContext.Budget
                .Where(b => b.Id == guid)
                .FirstOrDefaultAsync();

            return await getBudgetQuery;
        }

        public async Task<IEnumerable<BudgetModel>?> GetBudgetEntitiesAsync(
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order)
        {
            return await GetBudgetsQuery(fromDate, toDate, orderBy, order)
                .ToListAsync();
        }
        public async Task<IEnumerable<BudgetModel>?> GetBudgetEntitiesAsync(
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy,
            string? order)
        {
            return await GetBudgetsQuery(fromDate, toDate, orderBy, order)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Guid> CreateBudgetEntityAsync(BudgetModel newBudget)
        {
            _mainDbContext.Budget.Add(newBudget);
            await _mainDbContext.SaveChangesAsync();
            return newBudget.Id;
        }

        public async Task<bool> UpdateBudgetEntityDataAsync(BudgetModel budget)
        {
            _mainDbContext.Budget.Update(budget);
            await _mainDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteBudgetEntityAsync(BudgetModel budget)
        {
            using var transaction = await _mainDbContext.Database.BeginTransactionAsync();
            try
            {
                //Remove regural payments
                var reguralPaymentEntities = await _mainDbContext.Payments
                    .Where(p => p.IdBudget == budget.Id && p is PaymentModel)
                    .ToListAsync();

                var reguralPaymentAssignmentEntities = reguralPaymentEntities
                    .Join(
                        _mainDbContext.PaymentCategoryAssignments,
                        payments => payments.Id,
                        assignments => assignments.IdPayment,
                        (payments, assignments) => assignments);

                _mainDbContext.PaymentCategoryAssignments
                    .RemoveRange(reguralPaymentAssignmentEntities);
                _mainDbContext.Payments
                    .RemoveRange(reguralPaymentEntities);

                //Remove planned payments
                var plannedPaymentEntities = await _mainDbContext.Payments
                    .Where(p => p.IdBudget == budget.Id && p is PlannedPayment)
                    .ToListAsync();

                var plannedPaymentAssignmentEntities = plannedPaymentEntities
                    .Join(
                        _mainDbContext.PaymentCategoryAssignments,
                        payments => payments.Id,
                        assignments => assignments.IdPayment,
                        (payments, assignments) => assignments);

                _mainDbContext.PaymentCategoryAssignments
                    .RemoveRange(plannedPaymentAssignmentEntities);
                _mainDbContext.Payments
                    .RemoveRange(plannedPaymentEntities);

                //Remove incomes
                var incomeEntities = await _mainDbContext.Income
                    .Where(i => i.IdBudget == budget.Id)
                    .ToListAsync();

                var incomeAssignmentEntities = incomeEntities
                    .Join(
                    _mainDbContext.IncomeCategoryAssignments,
                    incomes => incomes.Id,
                    assignments => assignments.IdIncome,
                    (incomes, assignments) => assignments);

                _mainDbContext.IncomeCategoryAssignments
                    .RemoveRange(incomeAssignmentEntities);
                _mainDbContext.Income
                    .RemoveRange(incomeEntities);

                //Remove budget
                var budgetEntity = await _mainDbContext.Budget
                    .Where(b => b.Id == budget.Id)
                    .FirstOrDefaultAsync();
                _mainDbContext.Budget.Remove(budget);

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

        public async Task<int> GetBudgetsCountAsync()
        {
            return await _mainDbContext.Budget.CountAsync();
        }

        public async Task<decimal> GetBudgetIncomeWageSumAsync(Guid guid)
        {
            return await _mainDbContext.Income
                .Where(i => i.IdBudget == guid)
                .Select(x => x.Wage)
                .SumAsync();
        }

        public async Task<decimal> GetBudgetIncomeSavingsSumAsync(Guid guid)
        {
            return await _mainDbContext.Income
                .Where(i => i.IdBudget == guid)
                .Select(x => x.Savings)
                .SumAsync();
        }

        public async Task<decimal> GetBudgetRegularPaymentPriceSumAsync(Guid guid)
        {
            return await _mainDbContext.Payments
                .Where(i => i.IdBudget == guid && i is PaymentModel)
                .OfType<PaymentModel>()
                .Select(x => x.Price)
                .SumAsync();
        }

        public async Task<decimal> GetBudgetRegularPaymentRefundSumAsync(Guid guid)
        {
            return await _mainDbContext.Payments
                .Where(i => i.IdBudget == guid && i is PaymentModel)
                .OfType<PaymentModel>()
                .Select(x => x.Refund)
                .SumAsync();
        }

        public async Task<decimal> GetBudgetPlannedPaymentEstimatedSumAsync(Guid guid)
        {
            return await _mainDbContext.Payments
                .Where(i => i.IdBudget == guid && i is PlannedPayment)
                .OfType<PlannedPayment>()
                .Select(x => x.Estimated)
                .SumAsync();
        }

        public async Task<decimal> GetBudgetPlannedPaymentRealPriceSumAsync(Guid guid)
        {
            return await _mainDbContext.Payments
                .Where(i => i.IdBudget == guid && i is PlannedPayment)
                .OfType<PlannedPayment>()
                .Select(x => x.RealPrice)
                .SumAsync();
        }

        public async Task<decimal> GetBudgetNeedsCategorySumAsync(Guid guid)
        {

            var needsPayments = await _mainDbContext.Payments
                .Where(
                    payment => payment.IdBudget == guid &&
                    payment.IsPaid == true)
                .Join(
                    _mainDbContext.PaymentCategoryAssignments,
                    payment => payment.Id,
                    assignment => assignment.IdPayment,
                    (payment, assignment) => new { Payment = payment, Assignment = assignment })
                .Join(
                    _mainDbContext.Categories,
                    paymentAssignment => paymentAssignment.Assignment.IdCategory,
                    category => category.Id,
                    (paymentAssignment, category) => new { paymentAssignment.Payment, paymentAssignment.Assignment, Category = category })
                .Select(x => new
                {
                    Payment = x.Payment,
                    Assignment = x.Assignment,
                    Category = (PaymentCategoryModel)x.Category
                })
                .Where(x => x.Category.IsNeeds)
                .ToListAsync();

            var regularPayments = needsPayments
                .Select(x => x.Payment)
                .OfType<PaymentModel>();

            var plannedPayments = needsPayments
                .Select(x => x.Payment)
                .OfType<PlannedPayment>();

            decimal reguralPriceSum = regularPayments
                .Select(x => x.Price).Sum();
            decimal reguralRefundSum = regularPayments
                .Select(x => x.Refund).Sum();
            decimal plannedRealPriceSum = plannedPayments
                .Select(x => x.RealPrice).Sum();

            return (reguralPriceSum - reguralRefundSum) + plannedRealPriceSum;
        }
    }
}
