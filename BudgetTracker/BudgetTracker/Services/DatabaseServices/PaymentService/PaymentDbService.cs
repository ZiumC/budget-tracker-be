using AutoMapper;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices.PaymentService
{
    public class PaymentDbService : IPaymentDbService
    {
        private readonly MainDbContext _mainDbContext;
        private readonly IMapper _mapper;
        private readonly string _orderByDesc = "desc";

        public PaymentDbService(MainDbContext mainDbContext, IMapper mapper)
        {
            _mainDbContext = mainDbContext;
            _mapper = mapper;   
        }

        public async Task<IEnumerable<Payment>?> GetBudgetPaymentsAsync(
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
                    .Where(p => p.DateUpdated >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                getBudgetPaymentsQuery = getBudgetPaymentsQuery
                    .Where(p => p.DateUpdated <= toDate.Value);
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

        public async Task<Payment?> GetPaymentAsync(Guid guid)
        {
            var getPaymentQuery = _mainDbContext.Payment
                .Where(p => p.Id == guid)
                .FirstOrDefaultAsync();

            return await getPaymentQuery;
        }

        public async Task<Guid?> CreateBudgetPaymentAsync(Payment payment)
        {
            _mainDbContext.Payment.Add(payment);
            await _mainDbContext.SaveChangesAsync();
            return payment.Id;
        }

        public async Task<bool> UpdatPaymentDataAsync(Guid guid, Payment newPayment)
        {
            var oldPayment = await _mainDbContext.Payment
                .Where(p => p.Id == guid)
                .FirstOrDefaultAsync();

            if (oldPayment == null)
            {
                return false;
            }

            oldPayment.Name = newPayment.Name;
            oldPayment.Price = newPayment.Price;
            oldPayment.Refund = newPayment.Refund;
            oldPayment.IsPaid = newPayment.IsPaid;
            oldPayment.Comment = newPayment.Comment;
            oldPayment.DateUpdated = DateTime.Now;

            await _mainDbContext.SaveChangesAsync();
            return true;
        }
    }
}
