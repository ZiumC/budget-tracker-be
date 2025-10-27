using BudgetTracker.Models.DatabaseModels.MainDb.Payment;

namespace BudgetTracker.Models.Records
{
    public record PaymentsAssignmentsCategories
    {
        public required PaymentBase Payment { get; set; }
        public required PaymentCategoryAssignmentModel Assignment { get; set; }
        public required PaymentCategoryModel Category { get; set; }
    }
}
