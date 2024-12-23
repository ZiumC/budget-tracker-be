using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos
{
    public class BudgetBaseDto
    {
        [Required]
        [MinLength(3)]
        [MaxLength(5)]
        public string Name { get; set; }
        [Required]
        public DateTime DateStart { get; set; }
        [Required]
        public DateTime DateEnd { get; set; }
    }

    public class GetBudgetDto : BudgetBaseDto
    {
        public Guid Id { get; set; }
    }

    public class PostBudgetDto : BudgetBaseDto 
    {
        
    }
}
