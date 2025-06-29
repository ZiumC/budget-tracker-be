namespace BudgetTracker.Models.DatabaseModels.Income
{
    public class IncomeCategoryModel : CategoryModel
    {
        public virtual IncomeCategoryAssignmentModel? IncomeAssignment { get; set; }
    }
}
