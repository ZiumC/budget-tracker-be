using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;

namespace BudgetTracker.Models.Records
{
    public record PaymentCategory
    {
        public required PaymentBase Payment { get; set; }
        public CategoryModel? Category { get; set; }
    }
}
