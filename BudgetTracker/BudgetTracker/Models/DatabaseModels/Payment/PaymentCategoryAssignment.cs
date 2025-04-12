using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModels.Payment
{
    public class PaymentCategoryAssignment
    {
        public Guid Id { get; set; }
        public string? Comment { get; set; }
        public DateTime DateUpdated { get; set; }

        public Guid IdPaymentBase { get; set; }
        [ForeignKey(nameof(IdPaymentBase))]
        public virtual PaymentBase? Payment { get; set; }
        public Guid IdPaymentCategory { get; set; }
        [ForeignKey(nameof(IdPaymentCategory))]
        public virtual PaymentCategory? Category { get; set; }
    }
}
