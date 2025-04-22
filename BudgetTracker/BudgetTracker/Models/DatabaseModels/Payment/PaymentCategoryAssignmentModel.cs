using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModels.Payment
{
    public class PaymentCategoryAssignmentModel
    {
        public Guid Id { get; set; }
        public string? Comment { get; set; }
        public DateTime DateUpdated { get; set; }

        public virtual PaymentBase? Payment { get; set; }
        public Guid IdPaymentCategory { get; set; }
        [ForeignKey(nameof(IdPaymentCategory))]
        public virtual PaymentCategoryModel? Category { get; set; }
    }
}
