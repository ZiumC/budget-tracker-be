using BudgetTracker.Models.DatabaseModels;

namespace BudgetTracker.Models.DatabaseModel
{
    public class Budget
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }

        public virtual ICollection<Income>? Incomes { get; set; }
        public virtual ICollection<Payment>? Payments { get; set; }
        public virtual ICollection<PlannedPayment>? PlannedPayments { get; set; }
    }
}
