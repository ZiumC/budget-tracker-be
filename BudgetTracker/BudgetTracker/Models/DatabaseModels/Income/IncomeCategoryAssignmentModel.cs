using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModels.Income
{
    public class IncomeCategoryAssignmentModel
    {
        public Guid Id { get; set; }
        public string? Comment { get; set; }
        public DateTime DateUpdated { get; set; }

        public Guid? IdIncome { get; set; }
        [ForeignKey(nameof(IdIncome))]
        public virtual IncomeModel? Income { get; set; }

        public Guid? IdIncomeCategory { get; set; }
        [ForeignKey(nameof(IdIncomeCategory))]
        public virtual IncomeCategoryModel? IncomeCategory { get; set; }
    }
}
