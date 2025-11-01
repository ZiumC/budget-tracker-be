using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModels.MainDb.Income
{
    public class IncomeCategoryAssignmentModel
    {
        public Guid Id { get; set; }
        public string? Comment { get; set; }
        public DateTime DateUpdated { get; set; }

        public Guid? IdIncome { get; set; }
        [ForeignKey(nameof(IdIncome))]
        public virtual IncomeModel? Income { get; set; }

        public Guid? IdCategory { get; set; }
        [ForeignKey(nameof(IdCategory))]
        public virtual IncomeCategoryModel? IncomeCategory { get; set; }
    }
}
