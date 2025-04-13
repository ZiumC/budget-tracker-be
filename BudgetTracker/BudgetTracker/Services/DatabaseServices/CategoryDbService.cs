using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModels.Payment;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices
{
    public class CategoryDbService : ICategoryDbService
    {
        private readonly MainDbContext _mainDbContext;

        public CategoryDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }

        public async Task<PaymentCategoryAssignment?> GetPaymentCategoryAssignmentEntityAsync(
            Guid id)
        {
            return await _mainDbContext.PaymentCategoryAssignments
                .Where(pca => pca.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<PaymentCategory?> GetPaymentCategoryEntityAsync(Guid id)
        {
            return await _mainDbContext.Categories
                .OfType<PaymentCategory>()
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
        }
    }
}
