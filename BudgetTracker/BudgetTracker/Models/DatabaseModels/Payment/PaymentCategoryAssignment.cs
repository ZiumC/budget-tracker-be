using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModels.Payment
{
    public class PaymentCategoryAssignment
    {
        public Guid Id { get; set; }
        public string? Comment { get; set; }
        public DateTime DateUpdated { get; set; }

        /*
         * To disable unique constraint on columns IdPaymentBase and IdPaymentCategory,
         * need modify migration - set unique=false on indexes:
         *  - 'IX_PaymentCategoryAssignments_IdPaymentCategory'
         *  - 'IX_PaymentCategoryAssignments_IdPaymentBase'
         * Those indexes are in method 'migrationBuilder.CreateIndex'.
         */
        public Guid IdPaymentBase { get; set; }
        [ForeignKey(nameof(IdPaymentBase))]
        public virtual PaymentBase? Payment { get; set; }
        public Guid IdPaymentCategory { get; set; }
        [ForeignKey(nameof(IdPaymentCategory))]
        public virtual PaymentCategory? Category { get; set; }
    }
}
