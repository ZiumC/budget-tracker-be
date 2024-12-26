using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos
{
    public class BudgetBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        public DateTime DateStart { get; set; }
        [Required(ErrorMessage = "Field is required.")]
        public DateTime DateEnd { get; set; }
    }

    public class GetBudgetDto : BudgetBaseDto
    {
        public Guid Id { get; set; }
    }

    public class PutBudgetDto : BudgetBaseDto 
    {
        
    }
}
