using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModel
{
    public class Payment
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal Refund { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsPaid { get; set; }
        public string? Comment { get; set; }

        public Guid IdBudget { get; set; }
        [ForeignKey(nameof(IdBudget))]
        public virtual Budget? Budget { get; set; }
    }
}
