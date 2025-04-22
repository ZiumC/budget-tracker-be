using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModel
{
    public class IncomeModel
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public decimal Wage { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsSurplus { get; set; }

        public Guid IdBudget { get; set; }
        [ForeignKey(nameof(IdBudget))]
        public virtual BudgetModel? Budget { get; set; }
    }
}
