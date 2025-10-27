namespace BudgetTracker.Models.DatabaseModels.MainDb.Income
{
    public class IncomeCategoryModel : CategoryModel
    {
        public virtual IncomeCategoryAssignmentModel? IncomeAssignment { get; set; }
    }
}
