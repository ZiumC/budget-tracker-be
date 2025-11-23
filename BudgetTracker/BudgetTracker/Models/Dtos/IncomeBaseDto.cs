using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos
{
    public class IncomeBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        [Range(0.0, Double.MaxValue, ErrorMessage = "Must be greater than {1}.")]
        public decimal Earnings { get; set; }

        [Range(0.0, Double.MaxValue, ErrorMessage = "Must be greater than {1}.")]
        public decimal Savings { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        public bool IsSurplus { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        public bool ForSavings { get; set; }
    }

    public class GetIncomeDto : IncomeBaseDto
    {
        public DateTime DateUpdated { get; set; }
        public Guid Id { get; set; }
    }

    public class PostIncomeDto : IncomeBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        public Guid IdIncomeCategory { get; set; }
        [MaxLength(255, ErrorMessage = "Maximum length is {1}.")]
        public string? AssignmentComment { get; set; }
    }

    public class PutIncomeDto : IncomeBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        public Guid IdIncomeCategory { get; set; }
        [MaxLength(255, ErrorMessage = "Maximum length is {1}.")]
        public string? AssignmentComment { get; set; }
    }
}
