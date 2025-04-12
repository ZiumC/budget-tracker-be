using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModels.Payment
{
    public class PaymentCategory : CategoryBase
    {
        public bool IsNeeds { get; set; }
        public bool IsWants { get; set; }
        public bool IsSavings { get; set; }

        public Guid IdPaymentAssignment { get; set; }
        [ForeignKey(nameof(IdPaymentAssignment))]
        public virtual PaymentCategoryAssignment? PaymentAssignment { get; set; }
    }
}
