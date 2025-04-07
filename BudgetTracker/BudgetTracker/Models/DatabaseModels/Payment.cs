using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModel
{


    public class PaymentBase
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsPaid { get; set; }
        public string? Comment { get; set; }

        public Guid IdBudget { get; set; }
        [ForeignKey(nameof(IdBudget))]
        public virtual Budget? Budget { get; set; }
    }

    public class Payment : PaymentBase
    {
        public decimal Price { get; set; }
        public decimal Refund { get; set; }
    }

    public class PlannedPayment : PaymentBase
    {
        public decimal Estimated { get; set; }
        public decimal RealPrice { get; set; }
    }
}
