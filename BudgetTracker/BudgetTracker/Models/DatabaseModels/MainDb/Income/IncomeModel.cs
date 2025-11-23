using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModels.MainDb.Income
{
    public class IncomeModel : OwnedEntity
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public decimal Earnings { get; set; }
        public decimal Savings { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsSurplus { get; set; }
        public bool ForSavings { get; set; }

        public Guid IdBudget { get; set; }
        [ForeignKey(nameof(IdBudget))]
        public virtual BudgetModel? Budget { get; set; }
    }
}
