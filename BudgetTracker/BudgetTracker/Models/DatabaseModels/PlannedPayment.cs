using BudgetTracker.Models.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModels
{
    public class PlannedPayment
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Estimated { get; set; }
        public decimal RealPrice { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsPaid { get; set; }
        public string? Comment { get; set; }

        public Guid IdBudget { get; set; }
        [ForeignKey(nameof(IdBudget))]
        public virtual Budget? Budget { get; set; }
    }
}
