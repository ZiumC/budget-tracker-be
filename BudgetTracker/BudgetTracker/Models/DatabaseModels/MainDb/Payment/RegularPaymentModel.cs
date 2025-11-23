using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModels.MainDb.Payment
{
    public class PaymentBase : OwnedEntity
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsPaid { get; set; }

        public Guid IdBudget { get; set; }
        [ForeignKey(nameof(IdBudget))]
        public virtual BudgetModel? Budget { get; set; }
    }

    public class RegularPaymentModel : PaymentBase
    {
        public decimal Price { get; set; }
        public decimal Split { get; set; }
    }

    public class PlannedPaymentModel : PaymentBase
    {
        public decimal Estimated { get; set; }
        public decimal Actual { get; set; }
    }
}
