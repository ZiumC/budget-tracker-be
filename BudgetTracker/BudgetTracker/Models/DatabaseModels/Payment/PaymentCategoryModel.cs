namespace BudgetTracker.Models.DatabaseModels.Payment
{
    public class PaymentCategoryModel : CategoryModel
    {
        public bool IsNeeds { get; set; }
        public bool IsWants { get; set; }
        public bool IsSavings { get; set; }

        public virtual PaymentCategoryAssignmentModel? PaymentAssignment { get; set; }
    }
}
