using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.DatabaseModels.Income;

namespace BudgetTracker.Models.Records
{
    public record IncomeCategory
    {
        public required IncomeModel Income { get; set; }
        public CategoryModel? Category { get; set; }
    }
}
