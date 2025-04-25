using BudgetTracker.Models.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModels.Payment
{
    public class PaymentBase
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsPaid { get; set; }
        public string? Comment { get; set; }

        public Guid IdBudget { get; set; }
        [ForeignKey(nameof(IdBudget))]
        public virtual BudgetModel? Budget { get; set; }

        public Guid IdCategoryAssignment { get; set; }
        [ForeignKey(nameof(IdCategoryAssignment))]
        public virtual PaymentCategoryAssignmentModel? CategoryAssignment { get; set; }

    }

    public class PaymentModel : PaymentBase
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
