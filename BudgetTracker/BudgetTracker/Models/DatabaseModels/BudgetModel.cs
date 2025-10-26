using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.DatabaseModels.Income;
using BudgetTracker.Models.DatabaseModels.Payment;
using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModel
{
    public class BudgetModel
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }

        public Guid IdUser { get; set; }
        [ForeignKey(nameof(IdUser))]
        public virtual UserModel? User { get; set; }

        public virtual ICollection<IncomeModel>? Incomes { get; set; }
        public virtual ICollection<PaymentBase>? Payments { get; set; }
    }
}
