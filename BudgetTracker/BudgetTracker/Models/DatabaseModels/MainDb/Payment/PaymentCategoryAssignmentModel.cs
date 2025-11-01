using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModels.MainDb.Payment
{
    public class PaymentCategoryAssignmentModel
    {
        public Guid Id { get; set; }
        public string? Comment { get; set; }
        public DateTime DateUpdated { get; set; }

        public Guid? IdPayment { get; set; }
        [ForeignKey(nameof(IdPayment))]
        public virtual PaymentBase? Payment { get; set; }

        public Guid? IdCategory { get; set; }
        [ForeignKey(nameof(IdCategory))]
        public virtual PaymentCategoryModel? Category { get; set; }
    }
}
