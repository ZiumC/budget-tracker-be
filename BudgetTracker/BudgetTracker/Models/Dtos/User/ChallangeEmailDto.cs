using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos.User
{
    public class ChallangeEmailDto
    {
        public string? Email { get; set; }

        [Required]
        [MinLength(9, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(9, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Provided code is invalid")]
        public required string Code { get; set; }
    }
}
