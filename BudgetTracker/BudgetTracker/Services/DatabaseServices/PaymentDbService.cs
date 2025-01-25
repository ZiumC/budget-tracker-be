using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices
{
    public class PaymentDbService : IPaymentDbService
    {
        private readonly MainDbContext _mainDbContext;
        private readonly string _orderByDesc = DbServiceConfig.OrderByDesc;

        public PaymentDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }

        public async Task<IEnumerable<Payment>?> GetBudgetPaymentEntitiesAsync(
            Guid guid,
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy)
        {
            var getBudgetPaymentsQuery = _mainDbContext.Payment
                .Where(p => p.IdBudget == guid)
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

            getBudgetPaymentsQuery = getBudgetPaymentsQuery
                .OrderBy(p => p.DateUpdated);

            if (!string.IsNullOrEmpty(orderBy) &&
               orderBy.ToLower().Equals(_orderByDesc))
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

        public async Task<Guid?> CreateBudgetPaymentEntityAsync(Payment newPayment)
        {
            _mainDbContext.Payment.Add(newPayment);
            await _mainDbContext.SaveChangesAsync();
            return newPayment.Id;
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

        public async Task<int> GetBudgetPaymentsCountAsync(
            Guid guid,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var getBudgetPaymentsQuery = _mainDbContext.Payment
                .Where(p => p.IdBudget == guid)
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
    }
}
