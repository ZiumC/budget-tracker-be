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
         * need modify migration - set unique=false on indexe:
         *  - 'IX_PaymentCategoryAssignments_IdPaymentCategory'
         * This index is in method 'migrationBuilder.CreateIndex'.
         * 
         * To disable cascade delete between tables Payment-PaymentCategoryAssignment,
         * need modify migration - set onDelete=ReferentialAction.NoAction on index:
         *  - 'FK_Payments_PaymentCategoryAssignments_IdCategoryAssignment'
         * This index is in method 'migrationBuilder.CreateIndex'.
         */
        public virtual PaymentBase? Payment { get; set; }
        public Guid IdPaymentCategory { get; set; }
        [ForeignKey(nameof(IdPaymentCategory))]
        public virtual PaymentCategory? Category { get; set; }
    }
}
