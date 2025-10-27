using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Models.DatabaseModels.MainDb.Income;

namespace BudgetTracker.Models.Records
{
    public record IncomeCategory
    {
        public required IncomeModel Income { get; set; }
        public CategoryModel? Category { get; set; }
    }
}
