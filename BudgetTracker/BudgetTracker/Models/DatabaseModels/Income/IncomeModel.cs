using BudgetTracker.Models.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModels.Income
{
    public class IncomeModel
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public decimal Wage { get; set; }
        public decimal Savings { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsSurplus { get; set; }
        public bool ForSavings { get; set; }

        public Guid IdBudget { get; set; }
        [ForeignKey(nameof(IdBudget))]
        public virtual BudgetModel? Budget { get; set; }
    }
}
