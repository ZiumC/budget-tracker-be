using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetTracker.Models.DatabaseModel
{
    public class Income
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Wage { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsSurplus { get; set; }

        public Guid IdBudget { get; set; }
        [ForeignKey(nameof(IdBudget))]    
        public virtual Budget? Budget { get; set; }
    }
}
