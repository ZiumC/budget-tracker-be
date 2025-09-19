using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.DatabaseModels.Payment;

namespace BudgetTracker.Models.Records
{
    public record PaymentsCategories
    {
        public required PaymentBase Payment { get; set; }
        public CategoryModel? Category { get; set; }
    }
}
